using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Additional user information fields
        public string Gender { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        
        // Relationships with existing entities
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Comparison> Comparisons { get; set; } = new List<Comparison>();
        public virtual ICollection<UserReward> UserRewards { get; set; } = new List<UserReward>();
        public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
    }
} 