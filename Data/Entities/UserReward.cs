using System;

namespace Data.Entities
{
    public class UserReward
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public string Type { get; set; }
        public int Points { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // 关系
        public ApplicationUser ApplicationUser { get; set; }
    }
} 