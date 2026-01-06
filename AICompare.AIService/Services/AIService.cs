using AICompare.AIService.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace AICompare.AIService.Services
{
    public class AIService : IAIService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AIService> _logger;
        private readonly Dictionary<string, Func<string, Task<string>>> _modelHandlers;

        public AIService(IConfiguration configuration, ILogger<AIService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _modelHandlers = InitializeModelHandlers();
        }

        private Dictionary<string, Func<string, Task<string>>> InitializeModelHandlers()
        {
            return new Dictionary<string, Func<string, Task<string>>>(StringComparer.OrdinalIgnoreCase)
            {
                { "gpt4", GetOpenAIResponseAsync },
                { "claude", GetClaudeResponseAsync },
                { "deepseek", GetDeepSeekResponseAsync },
                { "gemini", GetGeminiResponseAsync }
            };
        }

        public async Task<string> GetResponseAsync(string prompt, string model)
        {
            if (string.IsNullOrEmpty(prompt))
            {
                return "提示内容不能为空";
            }

            try
            {
                if (_modelHandlers.TryGetValue(model, out var handler))
                {
                    return await handler(prompt);
                }
                else
                {
                    return $"不支持的模型: {model}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "调用AI模型发生错误: {Model}", model);
                return $"调用AI模型发生错误: {ex.Message}";
            }
        }

        private async Task<string> GetOpenAIResponseAsync(string prompt)
        {
            var apiKey = _configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API密钥未配置");
            
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            
            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var response = await httpClient.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

            return result.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() 
                ?? "无回复内容";
        }

        private async Task<string> GetClaudeResponseAsync(string prompt)
        {
            var apiKey = _configuration["Claude:ApiKey"] ?? throw new InvalidOperationException("Claude API密钥未配置");

            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
            httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
            
            var requestBody = new
            {
                model = "claude-3-5-sonnet-20241022",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                max_tokens = 1024
            };

            var response = await httpClient.PostAsync(
                "https://api.anthropic.com/v1/messages",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

            return result.GetProperty("content")[0].GetProperty("text").GetString() 
                ?? "无回复内容";
        }

        private async Task<string> GetDeepSeekResponseAsync(string prompt)
        {
            var apiKey = _configuration["DeepSeek:ApiKey"] ?? throw new InvalidOperationException("DeepSeek API密钥未配置");
            
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            
            var requestBody = new
            {
                model = "deepseek-chat",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.7
            };

            var response = await httpClient.PostAsync(
                "https://api.deepseek.com/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

            return result.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() 
                ?? "无回复内容";
        }

        private async Task<string> GetGeminiResponseAsync(string prompt)
        {
            var apiKey = _configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini API密钥未配置");
            
            var httpClient = new HttpClient();
            
            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var response = await httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

            return result.GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "无回复内容";
        }
    }
} 