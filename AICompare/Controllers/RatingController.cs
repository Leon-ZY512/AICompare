using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Data.Entities;
using Data.Repositories.Interfaces;
using Data.Context;
using System.Linq;
using AICompare.Services;
using AICompare.ViewModels;
using Rewards.API;

namespace AICompare.Controllers
{
    public class RatingController : Controller
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly RewardServiceAdapter _rewardService;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RatingController(
            IRatingRepository ratingRepository,
            RewardServiceAdapter rewardService,
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _ratingRepository = ratingRepository;
            _rewardService = rewardService;
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRating(int responseId, int instruction, int truthful, int harmless, int useful)
        {
            try
            {
                // 详细记录请求信息
                Console.WriteLine($"传统方式评分请求接收 - 参数: responseId={responseId}, instruction={instruction}, truthful={truthful}, harmless={harmless}, useful={useful}");
                Console.WriteLine($"请求方法: {Request.Method}, 是否AJAX: {Request.Headers["X-Requested-With"] == "XMLHttpRequest"}");
                Console.WriteLine($"Content-Type: {Request.ContentType}");
                
                // 记录表单数据
                foreach (var key in Request.Form.Keys)
                {
                    Console.WriteLine($"表单数据 - {key}: {Request.Form[key]}");
                }
                
                // 验证输入参数
                if (responseId <= 0)
                {
                    Console.WriteLine("评分失败：无效的responseId值 (<=0)");
                    return Json(new { success = false, message = "无效的响应ID" });
                }
                
                if (instruction < 1 || instruction > 5 || 
                    truthful < 1 || truthful > 5 || 
                    harmless < 1 || harmless > 5 || 
                    useful < 1 || useful > 5)
                {
                    Console.WriteLine("评分失败：评分数据无效 (不在1-5范围内)");
                    return Json(new { success = false, message = "评分需要在1-5之间" });
                }
                
                if (!User.Identity.IsAuthenticated)
                {
                    Console.WriteLine("评分失败：用户未登录");
                    return Json(new { success = false, message = "请先登录后再评分" });
                }
                
                // 获取当前用户ID
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    Console.WriteLine("评分失败：无法获取用户信息");
                    return Json(new { success = false, message = "无法获取用户信息" });
                }
                
                string userId = user.Id;
                Console.WriteLine($"用户ID: {userId}");
                
                // 获取回复信息以确保存在
                var response = _context.Responses.FirstOrDefault(r => r.Id == responseId);
                if (response == null)
                {
                    Console.WriteLine($"评分失败：未找到ID为 {responseId} 的回复");
                    return Json(new { success = false, message = "未找到该回复" });
                }
                
                Console.WriteLine($"找到响应 - ID: {response.Id}, 内容: {response.Content.Substring(0, Math.Min(50, response.Content.Length))}...");
                
                // 检查用户是否已经评分过此回复
                var existingRating = _context.Ratings.FirstOrDefault(r => r.ResponseId == responseId && r.ApplicationUserId == userId);
                if (existingRating != null)
                {
                    Console.WriteLine($"评分失败：用户已经对该回复评分 - 评分ID: {existingRating.Id}, 创建时间: {existingRating.CreatedAt}");
                    return Json(new { success = false, message = "您已经评分过此回复" });
                }
                
                // 计算平均分
                float averageScore = (instruction + truthful + harmless + useful) / 4.0f;
                Console.WriteLine($"计算的平均分: {averageScore}");

                // 创建评分记录
                var rating = new Rating
                {
                    ResponseId = responseId,
                    ApplicationUserId = userId,
                    InstructionScore = instruction,
                    TruthfulnessScore = truthful,
                    HarmlessnessScore = harmless,
                    UsefulnessScore = useful,
                    AverageScore = averageScore,
                    CreatedAt = DateTime.Now
                };

                try {
                    _ratingRepository.AddRating(rating);
                    Console.WriteLine($"成功添加评分 - ID: {rating.Id}");
                }
                catch (Exception ex) {
                    Console.WriteLine($"添加评分时出错: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    return Json(new { success = false, message = $"添加评分时出错: {ex.Message}" });
                }
                
                // 添加积分奖励
                try {
                    var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
                    await rewardsClient.AddRatingRewardAsync(userId, responseId);
                    Console.WriteLine("成功添加积分奖励");
                }
                catch (Exception ex) {
                    Console.WriteLine($"添加积分奖励时出错: {ex.Message}");
                    // 奖励添加失败不影响评分结果
                }
                
                return Json(new { success = true, message = "评分成功，感谢您的反馈！", averageScore = averageScore });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"评分处理过程中出现未处理异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return Json(new { success = false, message = "评分出错，请稍后再试" });
            }
        }
    }
} 