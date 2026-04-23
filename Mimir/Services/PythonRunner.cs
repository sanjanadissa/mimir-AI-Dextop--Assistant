using System.Diagnostics;
using System.IO;

namespace Mimir.Services
{
    public class PythonRunner
    {
        public async Task<(string output, string error, bool success)> RunScript(string pythonCode)
        {
            string tempFilePath = Path.Combine(Path.GetTempPath(), "ai_task.py");

            try
            {
                // Save code to temp file
                await File.WriteAllTextAsync(tempFilePath, pythonCode);

                // Run the Python script
                var processInfo = new ProcessStartInfo
                {
                    FileName = "python.exe",
                    Arguments = $"\"{tempFilePath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(processInfo))
                {
                    if (process == null)
                        return (string.Empty, "Failed to start Python process", false);

                    // Wait with timeout (30 seconds)
                    bool completed = process.WaitForExit(30000);

                    if (!completed)
                    {
                        process.Kill();
                        return (string.Empty, "Python script execution timeout (30 seconds)", false);
                    }

                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    // Success if exit code is 0 and no stderr
                    bool success = process.ExitCode == 0 && string.IsNullOrEmpty(error);

                    return (output, error, success);
                }
            }
            catch (Exception ex)
            {
                return (string.Empty, $"Error running Python script: {ex.Message}", false);
            }
            finally
            {
                // Delete temp file
                try
                {
                    if (File.Exists(tempFilePath))
                        File.Delete(tempFilePath);
                }
                catch { }
            }
        }
    }
}
