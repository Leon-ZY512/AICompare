using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class ComparisonHistory
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public string Question { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<AIResponse> Responses { get; set; } = new List<AIResponse>();
        public string SelectedModels { get; set; } // Store selected models, comma-separated
        
        // Navigation property
        public virtual ApplicationUser ApplicationUser { get; set; }
    }
} 