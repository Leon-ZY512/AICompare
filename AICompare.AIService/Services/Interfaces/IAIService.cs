namespace AICompare.AIService.Services.Interfaces
{
    public interface IAIService
    {
        Task<string> GetResponseAsync(string prompt, string model);
    }
} 