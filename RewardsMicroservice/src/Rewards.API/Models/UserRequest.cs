using System.ComponentModel.DataAnnotations;

namespace Rewards.API.Models
{
    public class CreateUserRequest
    {
        [Required]
        public string Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }
        
        public bool AddRegistrationReward { get; set; } = true;
    }
    
    public class UpdateUserRequest
    {
        [Required]
        public string Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
} 