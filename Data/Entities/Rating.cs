using System;

namespace Data.Entities
{
    public class Rating
    {
        public int Id { get; set; }
        public int ResponseId { get; set; }
        
        // Identity用户关联
        public string ApplicationUserId { get; set; }
        
        public int InstructionScore { get; set; }
        public int TruthfulnessScore { get; set; }
        public int HarmlessnessScore { get; set; }
        public int UsefulnessScore { get; set; }
        public float AverageScore { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Response Response { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
    }
}

