using System;
using System.Collections.Generic;

namespace Data.Entities
{
    public class Subscription
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Features { get; set; }
        public bool IsActive { get; set; }
        
        // 导航属性
        public ICollection<UserSubscription> UserSubscriptions { get; set; }
    }
} 