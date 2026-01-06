using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
    [Table("identity_user_rewards")]
    public class IdentityUserReward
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
    }
} 