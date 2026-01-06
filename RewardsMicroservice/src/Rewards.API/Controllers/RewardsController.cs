using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Rewards.API.Models;
using Rewards.Domain.Entities;
using Rewards.Domain.Services;

namespace Rewards.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RewardsController : ControllerBase
    {
        private readonly RewardService _rewardService;

        public RewardsController(RewardService rewardService)
        {
            _rewardService = rewardService;
        }

        [HttpGet("{userId}/total")]
        public async Task<ActionResult<int>> GetUserTotalPoints(string userId)
        {
            try
            {
                var totalPoints = await _rewardService.GetUserTotalPointsAsync(userId);
                return Ok(totalPoints);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"获取用户积分失败: {ex.Message}");
            }
        }

        [HttpGet("{userId}/history")]
        public async Task<ActionResult<List<Reward>>> GetUserRewardHistory(string userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var rewards = await _rewardService.GetUserRewardHistoryAsync(userId, page, pageSize);
                return Ok(rewards);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"获取用户积分历史失败: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddRewardPoints([FromBody] RewardRequest request)
        {
            try
            {
                await _rewardService.AddRewardPointsAsync(
                    request.UserId,
                    request.Points,
                    request.Type,
                    request.Description);
                    
                return Ok(new { success = true, message = "积分添加成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"添加积分失败: {ex.Message}");
            }
        }
        
        [HttpPost("byType")]
        public async Task<IActionResult> AddRewardPointsByType([FromBody] RewardTypeRequest request)
        {
            try
            {
                await _rewardService.AddRewardPointsByTypeAsync(
                    request.UserId,
                    request.TypeCode,
                    request.Description);
                    
                return Ok(new { success = true, message = "积分添加成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"添加积分失败: {ex.Message}");
            }
        }
        
        [HttpGet("{userId}/checkin")]
        public async Task<ActionResult<bool>> HasCheckedInToday(string userId)
        {
            try
            {
                var hasCheckedIn = await _rewardService.HasCheckedInTodayAsync(userId);
                return Ok(hasCheckedIn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"检查签到状态失败: {ex.Message}");
            }
        }
        
        [HttpPost("{userId}/checkin")]
        public async Task<IActionResult> ProcessDailyCheckin(string userId)
        {
            try
            {
                var result = await _rewardService.ProcessDailyCheckinAsync(userId);
                return Ok(new { 
                    success = result.success, 
                    points = result.points, 
                    message = result.message 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"处理签到失败: {ex.Message}");
            }
        }
        
        [HttpPost("registration")]
        public async Task<IActionResult> AddRegistrationReward([FromBody] RewardRequest request)
        {
            try
            {
                await _rewardService.AddRegistrationRewardAsync(request.UserId);
                return Ok(new { success = true, message = "注册奖励添加成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"添加注册奖励失败: {ex.Message}");
            }
        }
        
        [HttpPost("rating")]
        public async Task<IActionResult> AddRatingReward([FromBody] RatingRewardRequest request)
        {
            try
            {
                await _rewardService.AddRatingRewardAsync(request.UserId, request.ResponseId);
                return Ok(new { success = true, message = "评分奖励添加成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"添加评分奖励失败: {ex.Message}");
            }
        }
    }
} 