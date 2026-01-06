using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AICompare.ViewModels
{
    public class CompareResultsViewModel
    {
        public string Question { get; set; }
        public int CategoryId { get; set; }
        public List<string> SelectedModels { get; set; } = new List<string>();
        
        public string Gpt4Response { get; set; }
        public string ClaudeResponse { get; set; }
        public string DeepseekResponse { get; set; }
        public string GeminiResponse { get; set; }
        
        public int? Gpt4ResponseId { get; set; }
        public int? ClaudeResponseId { get; set; }
        public int? DeepseekResponseId { get; set; }
        public int? GeminiResponseId { get; set; }
        
        public int QuestionId { get; set; }
        
        public SelectList Categories { get; set; }
    }
} 