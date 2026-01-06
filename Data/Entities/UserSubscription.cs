using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
    public class UserSubscription
    {
        public int Id { get; set; }
        public int SubscriptionId { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        // Identity用户关联
        public string ApplicationUserId { get; set; }
        
        // 关系
        public Subscription Subscription { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
} 