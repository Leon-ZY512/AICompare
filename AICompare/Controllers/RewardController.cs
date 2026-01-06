using System;
using System.Threading.Tasks;
using Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AICompare.Services;
using Microsoft.AspNetCore.Identity;
using Rewards.API;

namespace AICompare.Controllers
{
    public class RewardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RewardServiceAdapter _rewardService;

        public RewardController(
            UserManager<ApplicationUser> userManager,
            RewardServiceAdapter rewardService)
        {
            _userManager = userManager;
            _rewardService = rewardService;
        }

        [HttpPost]
        public async Task<IActionResult> DailyCheckin()
        {
            bool success = false;
            string message = string.Empty;
            int points = 0;

            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    // 获取Identity用户信息
                    var user = await _userManager.GetUserAsync(User);
                    
                    if (user != null)
                    {
                        var rewardsClient = HttpContext.RequestServices.GetRequiredService<RewardsAPIClient>();
                        var result = await rewardsClient.ProcessDailyCheckinAsync(user.Id);
                        
                        success = result.success;
                        points = result.points;
                        message = result.message;
                    }
                    else
                    {
                        message = "无法获取用户信息";
                    }
                }
                else
                {
                    message = "请先登录";
                }
            }
            catch (Exception ex)
            {
                message = "签到处理出错：" + ex.Message;
            }

            // 返回JSON结果
            return Json(new { 
                success = success, 
                message = message, 
                points = points 
            });
        }
    }
} 