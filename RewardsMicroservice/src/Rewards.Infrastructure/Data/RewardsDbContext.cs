using Microsoft.EntityFrameworkCore;
using Rewards.Domain.Entities;
using Rewards.Domain.Interfaces;

namespace Rewards.Infrastructure.Data
{
    public class RewardsDbContext : DbContext, IRewardsDbContext
    {
        public RewardsDbContext(DbContextOptions<RewardsDbContext> options) : base(options)
        {
        }

        public DbSet<Reward> Rewards { get; set; }
        public DbSet<RewardType> RewardTypes { get; set; }
        public DbSet<User> Users { get; set; }

        // 显式实现IRewardsDbContext接口
        DbSet<User> IRewardsDbContext.Users => Users;
        DbSet<Reward> IRewardsDbContext.Rewards => Rewards;
        DbSet<RewardType> IRewardsDbContext.RewardTypes => RewardTypes;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置Reward表
            modelBuilder.Entity<Reward>()
                .ToTable("rewards");

            // 配置RewardType表
            modelBuilder.Entity<RewardType>()
                .ToTable("reward_types");
                
            // 配置User表
            modelBuilder.Entity<User>()
                .ToTable("users");
                
            // 初始化奖励类型数据
            modelBuilder.Entity<RewardType>().HasData(
                new RewardType { 
                    Id = 1, 
                    Code = "registration", 
                    Name = "注册奖励", 
                    DefaultPoints = 50, 
                    Description = "新用户注册奖励积分", 
                    IsActive = true 
                },
                new RewardType { 
                    Id = 2, 
                    Code = "daily_checkin", 
                    Name = "每日签到", 
                    DefaultPoints = 10, 
                    Description = "用户每日签到奖励积分", 
                    IsActive = true 
                },
                new RewardType { 
                    Id = 3, 
                    Code = "rating", 
                    Name = "评分奖励", 
                    DefaultPoints = 5, 
                    Description = "用户对回复进行评分的奖励积分", 
                    IsActive = true 
                }
            );
        }
    }
} 