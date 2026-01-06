using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLoginAt { get; set; }

        // 导航属性
        public virtual ICollection<Question> Questions { get; set; }
        public virtual ICollection<Rating> Ratings { get; set; }
        public virtual ICollection<Comparison> Comparisons { get; set; }
        public ICollection<UserReward> UserRewards { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
        public ICollection<UserSubscription> UserSubscriptions { get; set; }
    }
}

