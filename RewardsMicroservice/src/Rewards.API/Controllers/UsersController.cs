using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Rewards.API.Models;
using Rewards.Domain.Entities;
using Rewards.Domain.Services;

namespace Rewards.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly RewardService _rewardService;

        public UsersController(UserService userService, RewardService rewardService)
        {
            _userService = userService;
            _rewardService = rewardService;
        }
        
        [HttpGet("{userId}")]
        public async Task<ActionResult<User>> GetUser(string userId)
        {
            try
            {
                var user = await _userService.GetUserAsync(userId);
                if (user == null)
                    return NotFound($"用户ID '{userId}' 不存在");
                    
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"获取用户信息失败: {ex.Message}");
            }
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                var user = new User
                {
                    Id = request.Id,
                    Username = request.Username,
                    Email = request.Email,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                
                await _userService.CreateUserAsync(user);
                
                // 添加注册奖励积分
                if (request.AddRegistrationReward)
                {
                    await _rewardService.AddRegistrationRewardAsync(user.Id);
                }
                
                return Ok(new { success = true, message = "用户创建成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"创建用户失败: {ex.Message}");
            }
        }
        
        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
        {
            try
            {
                var user = new User
                {
                    Id = request.Id,
                    Username = request.Username,
                    Email = request.Email,
                    IsActive = request.IsActive
                };
                
                await _userService.UpdateUserAsync(user);
                return Ok(new { success = true, message = "用户信息更新成功" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"更新用户信息失败: {ex.Message}");
            }
        }
        
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeactivateUser(string userId)
        {
            try
            {
                await _userService.DeactivateUserAsync(userId);
                return Ok(new { success = true, message = "用户已停用" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"停用用户失败: {ex.Message}");
            }
        }
        
        [HttpGet("{userId}/exists")]
        public async Task<ActionResult<bool>> UserExists(string userId)
        {
            try
            {
                var exists = await _userService.UserExistsAsync(userId);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"检查用户是否存在失败: {ex.Message}");
            }
        }
        
        [HttpGet("{userId}/isActive")]
        public async Task<ActionResult<bool>> IsUserActive(string userId)
        {
            try
            {
                var isActive = await _userService.IsUserActiveAsync(userId);
                return Ok(isActive);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"检查用户是否激活失败: {ex.Message}");
            }
        }
    }
} 