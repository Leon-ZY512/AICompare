using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class Response
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public float? ProcessingTime { get; set; }
        public int QuestionId { get; set; }
        public int ModelId { get; set; }

        // 导航属性
        public virtual Question Question { get; set; }
        public virtual AIModel Model { get; set; }
        public virtual ICollection<Rating> Ratings { get; set; }
        public virtual ICollection<ComparisonResponse> ComparisonResponses { get; set; }
    }
} 