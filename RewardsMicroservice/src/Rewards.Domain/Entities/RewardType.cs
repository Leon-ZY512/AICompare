using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rewards.Domain.Entities
{
    [Table("reward_types")]
    public class RewardType
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Required]
        [Column("code")]
        [MaxLength(50)]
        public string Code { get; set; }
        
        [Required]
        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        [Column("points")]
        public int DefaultPoints { get; set; }
        
        [Column("description")]
        [MaxLength(255)]
        public string Description { get; set; }
        
        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
} 