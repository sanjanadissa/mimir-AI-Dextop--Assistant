using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mimir.Services
{
    public class GroqService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private DateTime _lastRequestTime = DateTime.MinValue;
        private const int MinimumRequestDelayMs = 1000; // 1 second minimum delay between requests

        private const string ApiEndpoint = "https://api.groq.com/openai/v1/chat/completions";
        private const string Model = "llama-3.3-70b-versatile";

        private const string SystemPrompt = @"You are a Windows desktop assistant. Generate self-contained Python code to complete the user request.
STRICT RULES:
- Use Python built-in methods to find all system paths (os.path.expanduser, os.getenv etc)
- Never hardcode any file paths or usernames
- Always wrap entire code in try/except
- Print SUCCESS: followed by result message on success
- Print FAILED: followed by error message on failure  
- Always use exit(1) on failure
- Install any required pip packages inside the script itself using subprocess before importing them
- Return ONLY raw Python code with no markdown, no explanations, no code blocks";

        public GroqService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GetPythonCode(string userMessage)
        {
            var request = new
            {
                model = Model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = SystemPrompt
                    },
                    new
                    {
                        role = "user",
                        content = userMessage
                    }
                },
                temperature = 0.2
            };

            return await CallGroqApi(request);
        }

        public async Task<string> FixPythonCode(string code, string error)
        {
            string fixPrompt = $@"The following Python code failed with an error. Please fix it.

Original code:
{code}

Error:
{error}

Return ONLY the fixed Python code with no markdown, no explanations, no code blocks.";

            var request = new
            {
                model = Model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = SystemPrompt
                    },
                    new
                    {
                        role = "user",
                        content = fixPrompt
                    }
                },
                temperature = 0.2
            };

            return await CallGroqApi(request);
        }

        private async Task<string> CallGroqApi(object request)
        {
            try
            {
                // Rate limiting: ensure minimum delay between requests
                var timeSinceLastRequest = DateTime.UtcNow - _lastRequestTime;
                if (timeSinceLastRequest.TotalMilliseconds < MinimumRequestDelayMs)
                {
                    await Task.Delay((int)(MinimumRequestDelayMs - timeSinceLastRequest.TotalMilliseconds));
                }
                _lastRequestTime = DateTime.UtcNow;

                string jsonContent = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(ApiEndpoint, content);

                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorObj = JObject.Parse(responseBody);
                        var errorMessage = errorObj["error"]?["message"]?.ToString() ?? 
                                         errorObj["error"]?["type"]?.ToString() ?? 
                                         response.StatusCode.ToString();
                        
                        // Check for rate limit errors
                        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests || 
                            errorMessage.Contains("rate_limit", StringComparison.OrdinalIgnoreCase))
                        {
                            return $"API Rate Limited: You've made too many requests. Please wait a moment before trying again.\n\nDetails: {errorMessage}";
                        }

                        // Check for authentication errors
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            return $"API Authentication Failed: Your Groq API key is invalid or expired. Please check your API key in appsettings.json.\n\nDetails: {errorMessage}";
                        }

                        return $"API Error ({(int)response.StatusCode}): {errorMessage}";
                    }
                    catch
                    {
                        return $"API Error: Response status code does not indicate success: {(int)response.StatusCode} ({response.ReasonPhrase})";
                    }
                }

                var jObject = JObject.Parse(responseBody);

                // Extract content from choices[0].message.content
                var textContent = jObject["choices"]?[0]?["message"]?["content"]?.ToString();

                if (string.IsNullOrEmpty(textContent))
                {
                    return "No response from API";
                }

                // Clean up markdown code blocks if present
                textContent = textContent.Replace("```python", "").Replace("```", "").Trim();

                return textContent;
            }
            catch (HttpRequestException ex)
            {
                return $"Network Error: Unable to connect to Groq API. Please check your internet connection.\n\nDetails: {ex.Message}";
            }
            catch (TaskCanceledException ex)
            {
                return $"Timeout Error: API request took too long. Please try again.\n\nDetails: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error calling Groq API: {ex.Message}";
            }
        }
    }
}
