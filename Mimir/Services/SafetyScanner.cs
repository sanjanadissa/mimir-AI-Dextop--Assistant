namespace Mimir.Services
{
    public class SafetyScanner
    {
        private static readonly string[] DangerousPatterns = new[]
        {
            "Format-Volume",
            "rm -rf",
            "del /f /s /q c:\\",
            "rd /s /q c:\\",
            "os.remove(os.environ",
            "shutil.rmtree(os.environ",
            "subprocess.run([\"format\"",
            "HKEY_LOCAL_MACHINE",
            "RegDeleteKey",
            "os.system(\"shutdown\"",
            "os.system(\"del\"",
            "eval(",
            "exec(compile("
        };

        public (bool isDangerous, string reason) Scan(string code)
        {
            // Check for each dangerous pattern
            foreach (var pattern in DangerousPatterns)
            {
                if (code.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                {
                    return (true, $"Potentially dangerous command detected: {pattern}");
                }
            }

            // Check for urllib + exec combination
            if (code.Contains("urllib.request", StringComparison.OrdinalIgnoreCase) &&
                code.Contains("exec(", StringComparison.OrdinalIgnoreCase))
            {
                return (true, "Potentially dangerous combination: urllib.request with exec()");
            }

            return (false, string.Empty);
        }
    }
}
