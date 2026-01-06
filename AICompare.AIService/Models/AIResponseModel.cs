namespace AICompare.AIService.Models
{
    public class AIResponseModel
    {
        public string Content { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Error { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Model { get; set; } = string.Empty;
    }
} 