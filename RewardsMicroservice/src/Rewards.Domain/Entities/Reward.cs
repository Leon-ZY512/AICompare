using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rewards.Domain.Entities
{
    [Table("rewards")]
    public class Reward
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Required]
        [Column("user_id")]
        public string UserId { get; set; }
        
        [Required]
        [Column("points")]
        public int Points { get; set; }
        
        [Required]
        [Column("type")]
        [MaxLength(50)]
        public string Type { get; set; }
        
        [Column("description")]
        [MaxLength(255)]
        public string Description { get; set; }
        
        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        // 新增字段
        [Column("is_active")]
        public bool IsActive { get; set; } = true;
        
        [Column("expiry_date")]
        public DateTime? ExpiryDate { get; set; }
    }
} 