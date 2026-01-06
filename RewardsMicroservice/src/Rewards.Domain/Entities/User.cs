using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rewards.Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }
        
        [Column("username")]
        [MaxLength(100)]
        public string Username { get; set; }
        
        [Column("email")]
        [MaxLength(100)]
        public string Email { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
} 