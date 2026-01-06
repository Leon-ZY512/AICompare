using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class Comparison
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Title { get; set; }
        public int QuestionId { get; set; }
        
        // Identity用户关联
        public string ApplicationUserId { get; set; }

        // 导航属性
        public virtual Question Question { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        public virtual ICollection<ComparisonResponse> ComparisonResponses { get; set; }
    }
} 