using System;
using System.Threading.Tasks;
using Rewards.API;

namespace AICompare.Services
{
    public class RewardServiceAdapter
    {
        private readonly RewardsAPIClient _rewardsClient;

        public RewardServiceAdapter(RewardsAPIClient rewardsClient)
        {
            _rewardsClient = rewardsClient;
        }

        public async Task<int> GetIdentityUserTotalPointsAsync(string userId)
        {
            return await _rewardsClient.GetUserTotalPointsAsync(userId);
        }

        public async Task AddIdentityRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }

        public async Task<bool> HasIdentityUserCheckedInTodayAsync(string userId)
        {
            return await _rewardsClient.HasCheckedInTodayAsync(userId);
        }

        public async Task<(bool success, int points, string message)> ProcessDailyCheckinAsync(string userId)
        {
            return await _rewardsClient.ProcessDailyCheckinAsync(userId);
        }

        public async Task AddRatingRewardAsync(string userId, int responseId)
        {
            await _rewardsClient.AddRatingRewardAsync(userId, responseId);
        }
        
        // 兼容原有API，用于过渡期
        public async Task<int> GetUserTotalPointsAsync(int userId)
        {
            return 0; // 不再支持传统用户
        }
        
        public async Task AddRewardPointsAsync(int userId, int points, string type, string description = null)
        {
            // 不再支持传统用户
            Console.WriteLine($"Attempted to add points for traditional user {userId}, but this user type is no longer supported");
        }
        
        public async Task AddRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }
        
        public async Task AddIdentityUserRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }
        
        public async Task<bool> HasCheckedInTodayAsync(int userId)
        {
            return false; // 不再支持传统用户
        }
    }
} 