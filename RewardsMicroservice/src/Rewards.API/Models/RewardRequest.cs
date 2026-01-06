using System.ComponentModel.DataAnnotations;

namespace Rewards.API.Models
{
    public class RewardRequest
    {
        [Required]
        public string UserId { get; set; }
        
        public int Points { get; set; }
        
        public string Type { get; set; }
        
        public string Description { get; set; }
    }
    
    public class RewardTypeRequest
    {
        [Required]
        public string UserId { get; set; }
        
        [Required]
        public string TypeCode { get; set; }
        
        public string Description { get; set; }
    }
    
    public class RatingRewardRequest
    {
        [Required]
        public string UserId { get; set; }
        
        [Required]
        public int ResponseId { get; set; }
    }
} 