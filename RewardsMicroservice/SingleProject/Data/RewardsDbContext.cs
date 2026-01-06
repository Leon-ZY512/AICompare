using Microsoft.EntityFrameworkCore;
using RewardsMicroservice.SingleProject.Models;

namespace RewardsMicroservice.SingleProject.Data
{
    public class RewardsDbContext : DbContext
    {
        public RewardsDbContext(DbContextOptions<RewardsDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Reward> Rewards { get; set; }
        public DbSet<RewardType> RewardTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 配置User实体
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired();
            });

            // 配置Reward实体
            modelBuilder.Entity<Reward>(entity =>
            {
                entity.ToTable("rewards");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
                entity.Property(e => e.Points).HasColumnName("points").IsRequired();
                entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired();
                entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            });

            // 配置RewardType实体
            modelBuilder.Entity<RewardType>(entity =>
            {
                entity.ToTable("reward_types");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Points).HasColumnName("points").IsRequired();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired();
            });

            // 设置初始数据
            modelBuilder.Entity<RewardType>().HasData(
                new RewardType { Id = 1, Code = "registration", Name = "注册奖励", Points = 50, Description = "新用户注册奖励积分", IsActive = true },
                new RewardType { Id = 2, Code = "daily_checkin", Name = "每日签到", Points = 10, Description = "用户每日签到奖励积分", IsActive = true },
                new RewardType { Id = 3, Code = "rating", Name = "评分奖励", Points = 5, Description = "用户对回复进行评分的奖励积分", IsActive = true }
            );
        }
    }
} 