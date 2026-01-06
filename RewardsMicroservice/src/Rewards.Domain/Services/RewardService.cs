using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rewards.Domain.Entities;
using Rewards.Domain.Interfaces;

namespace Rewards.Domain.Services
{
    public class RewardService
    {
        private readonly IRewardsDbContext _context;

        public RewardService(IRewardsDbContext context)
        {
            _context = context;
        }
        
        /// <summary>
        /// 获取用户总积分
        /// </summary>
        public async Task<int> GetUserTotalPointsAsync(string userId)
        {
            // 检查用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
                return 0;
                
            // 检查用户是否存在于奖励表中
            var hasRewards = await _context.Rewards.AnyAsync(r => r.UserId == userId);
            
            if (!hasRewards)
                return 0;
                
            return await _context.Rewards
                .Where(r => r.UserId == userId && r.IsActive)
                .SumAsync(r => r.Points);
        }
        
        /// <summary>
        /// 添加用户奖励积分
        /// </summary>
        public async Task AddRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            // 验证用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception($"用户ID '{userId}' 不存在");
                
            if (!user.IsActive)
                throw new Exception($"用户ID '{userId}' 已停用");
                
            var reward = new Reward
            {
                UserId = userId,
                Points = points,
                Type = type,
                Description = description,
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            
            _context.Rewards.Add(reward);
            await _context.SaveChangesAsync();
        }
        
        /// <summary>
        /// 添加用户奖励积分（按奖励类型编码）
        /// </summary>
        public async Task AddRewardPointsByTypeAsync(string userId, string typeCode, string description = null)
        {
            // 验证用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception($"用户ID '{userId}' 不存在");
                
            if (!user.IsActive)
                throw new Exception($"用户ID '{userId}' 已停用");
                
            // 获取奖励类型
            var rewardType = await _context.RewardTypes
                .FirstOrDefaultAsync(rt => rt.Code == typeCode && rt.IsActive);
                
            if (rewardType == null)
                throw new Exception($"无效的奖励类型编码: {typeCode}");
                
            // 添加奖励积分
            await AddRewardPointsAsync(userId, rewardType.DefaultPoints, typeCode, 
                description ?? rewardType.Description);
        }
        
        /// <summary>
        /// 检查用户今天是否已签到
        /// </summary>
        public async Task<bool> HasCheckedInTodayAsync(string userId)
        {
            // 验证用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
                return false;
                
            var today = DateTime.Today;
            return await _context.Rewards
                .AnyAsync(r => r.UserId == userId && 
                               r.Type == "daily_checkin" && 
                               r.CreatedAt.Date == today);
        }
        
        /// <summary>
        /// 获取用户积分历史
        /// </summary>
        public async Task<List<Reward>> GetUserRewardHistoryAsync(string userId, int page = 1, int pageSize = 20)
        {
            // 验证用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception($"用户ID '{userId}' 不存在");
                
            return await _context.Rewards
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        
        /// <summary>
        /// 为新注册用户添加奖励积分
        /// </summary>
        public async Task AddRegistrationRewardAsync(string userId)
        {
            await AddRewardPointsByTypeAsync(userId, "registration", "新用户注册奖励");
        }
        
        /// <summary>
        /// 用户每日签到奖励
        /// </summary>
        public async Task<(bool success, int points, string message)> ProcessDailyCheckinAsync(string userId)
        {
            // 验证用户是否存在并且处于激活状态
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return (false, 0, $"用户ID '{userId}' 不存在");
                
            if (!user.IsActive)
                return (false, 0, $"用户ID '{userId}' 已停用");
                
            // 检查用户今天是否已经签到
            bool hasCheckedIn = await HasCheckedInTodayAsync(userId);
            
            if (!hasCheckedIn)
            {
                // 获取签到奖励积分值
                var rewardType = await _context.RewardTypes
                    .FirstOrDefaultAsync(rt => rt.Code == "daily_checkin" && rt.IsActive);
                    
                if (rewardType == null)
                    return (false, 0, "签到奖励类型未定义");
                    
                // 添加签到奖励
                await AddRewardPointsAsync(userId, rewardType.DefaultPoints, "daily_checkin", "每日签到奖励");
                return (true, rewardType.DefaultPoints, "恭喜！您获得了每日签到奖励");
            }
            
            return (false, 0, "您今天已经签到过了");
        }
        
        /// <summary>
        /// 用户评分奖励
        /// </summary>
        public async Task AddRatingRewardAsync(string userId, int responseId)
        {
            await AddRewardPointsByTypeAsync(userId, "rating", $"Rating response #{responseId}");
        }
    }
} 