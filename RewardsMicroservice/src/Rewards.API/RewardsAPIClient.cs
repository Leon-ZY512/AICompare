using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Rewards.API.Models;
using Rewards.Domain.Entities;

namespace Rewards.API
{
    /// <summary>
    /// 奖励服务API客户端，用于主应用调用奖励微服务
    /// </summary>
    public class RewardsAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        /// <summary>
        /// 初始化客户端
        /// </summary>
        /// <param name="baseUrl">奖励服务的基础URL，例如 "https://rewards-api.example.com/api"</param>
        public RewardsAPIClient(string baseUrl)
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl.TrimEnd('/');
        }

        #region 用户管理

        /// <summary>
        /// 创建用户
        /// </summary>
        public async Task CreateUserAsync(string userId, string username, string email, bool addRegistrationReward = true)
        {
            var request = new CreateUserRequest
            {
                Id = userId,
                Username = username,
                Email = email,
                AddRegistrationReward = addRegistrationReward
            };
            
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/users", request);
            response.EnsureSuccessStatusCode();
        }
        
        /// <summary>
        /// 更新用户信息
        /// </summary>
        public async Task UpdateUserAsync(string userId, string username, string email, bool isActive = true)
        {
            var request = new UpdateUserRequest
            {
                Id = userId,
                Username = username,
                Email = email,
                IsActive = isActive
            };
            
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/users", request);
            response.EnsureSuccessStatusCode();
        }
        
        /// <summary>
        /// 停用用户
        /// </summary>
        public async Task DeactivateUserAsync(string userId)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/users/{userId}");
            response.EnsureSuccessStatusCode();
        }
        
        /// <summary>
        /// 检查用户是否存在
        /// </summary>
        public async Task<bool> UserExistsAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/users/{userId}/exists");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<bool>();
        }
        
        /// <summary>
        /// 检查用户是否激活
        /// </summary>
        public async Task<bool> IsUserActiveAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/users/{userId}/isActive");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<bool>();
        }
        
        #endregion
        
        #region 积分管理

        /// <summary>
        /// 获取用户总积分
        /// </summary>
        public async Task<int> GetUserTotalPointsAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/rewards/{userId}/total");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }

        /// <summary>
        /// 检查用户今天是否已经签到
        /// </summary>
        public async Task<bool> HasCheckedInTodayAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/rewards/{userId}/checkin");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<bool>();
        }

        /// <summary>
        /// 用户签到
        /// </summary>
        public async Task<(bool success, int points, string message)> ProcessDailyCheckinAsync(string userId)
        {
            var response = await _httpClient.PostAsync($"{_baseUrl}/rewards/{userId}/checkin", null);
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<CheckinResult>();
            return (result.Success, result.Points, result.Message);
        }

        /// <summary>
        /// 添加用户积分
        /// </summary>
        public async Task AddRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            var request = new RewardRequest
            {
                UserId = userId,
                Points = points,
                Type = type,
                Description = description
            };
            
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/rewards", request);
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// 添加用户评分奖励
        /// </summary>
        public async Task AddRatingRewardAsync(string userId, int responseId)
        {
            var request = new RatingRewardRequest
            {
                UserId = userId,
                ResponseId = responseId
            };
            
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/rewards/rating", request);
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// 添加注册奖励
        /// </summary>
        public async Task AddRegistrationRewardAsync(string userId)
        {
            var request = new RewardRequest { UserId = userId };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/rewards/registration", request);
            response.EnsureSuccessStatusCode();
        }
        
        #endregion
    }

    /// <summary>
    /// 签到结果
    /// </summary>
    internal class CheckinResult
    {
        public bool Success { get; set; }
        public int Points { get; set; }
        public string Message { get; set; }
    }
} 