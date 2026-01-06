using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? ParentQuestionId { get; set; }
        public int? CategoryId { get; set; }
        
        // Identity用户关联
        public string ApplicationUserId { get; set; }
        
        // 关系
        public ApplicationUser ApplicationUser { get; set; }
        public Category Category { get; set; }
        public Question ParentQuestion { get; set; }
        public ICollection<Question> ChildQuestions { get; set; }
        public ICollection<Response> Responses { get; set; }
        public ICollection<Comparison> Comparisons { get; set; }
    }
} 