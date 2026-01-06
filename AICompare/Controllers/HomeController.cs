using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Data.Entities;
using AICompare.ViewModels;
using Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Data.Context;
using AICompare.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Rewards.API;

namespace AICompare.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IComparisonHistoryRepository _comparisonHistoryRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly AppDbContext _context;
    private readonly RewardServiceAdapter _rewardService;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(
        ILogger<HomeController> logger,
        IComparisonHistoryRepository comparisonHistoryRepository,
        ICategoryRepository categoryRepository,
        AppDbContext context,
        RewardServiceAdapter rewardService,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _comparisonHistoryRepository = comparisonHistoryRepository;
        _categoryRepository = categoryRepository;
        _context = context;
        _rewardService = rewardService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var currentUser = HttpContext.Session.GetString("CurrentUser");
        string userId = null;
        bool isIdentityUser = User.Identity.IsAuthenticated;
        
        // Set default as non-Premium user
        ViewBag.HasActiveSubscription = false;
        
        // 检查用户登录状态（支持两种方式：传统Session或Identity身份验证）
        if (isIdentityUser)
        {
            // 使用Identity系统获取用户信息
            var userManager = HttpContext.RequestServices.GetService(typeof(Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>)) as Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>;
            if (userManager != null)
            {
                var applicationUser = await userManager.GetUserAsync(User);
                if (applicationUser != null)
                {
                    userId = applicationUser.Id;
                    
                    // 显示用户名而不是电子邮件地址
                    if (!string.IsNullOrEmpty(applicationUser.UserName) && applicationUser.UserName != applicationUser.Email)
                    {
                        currentUser = applicationUser.UserName;
                    }
                    else if (!string.IsNullOrEmpty(applicationUser.Email))
                    {
                        // 使用电子邮件前缀作为用户名
                        currentUser = applicationUser.Email.Split('@')[0];
                    }
                    
                    HttpContext.Session.SetString("CurrentUser", currentUser);
                    HttpContext.Session.SetString("UserId", userId);
                    
                    // 获取Identity用户的积分和签到状态
                    var rewardsClient = HttpContext.RequestServices.GetRequiredService<RewardsAPIClient>();

                    try {
                        // 检查用户是否存在于奖励系统中
                        bool userExists = await rewardsClient.UserExistsAsync(userId);
                        if (!userExists) {
                            // 如果用户不存在，创建用户记录
                            await rewardsClient.CreateUserAsync(userId, currentUser, applicationUser.Email);
                            Console.WriteLine($"为用户 {currentUser} 创建了奖励系统记录");
                        }
                        
                        var totalPoints = await rewardsClient.GetUserTotalPointsAsync(userId);
                        ViewBag.TotalPoints = totalPoints;
                        ViewBag.PointsValue = (totalPoints / 100.0).ToString("C2");
                        ViewBag.HasCheckedIn = await rewardsClient.HasCheckedInTodayAsync(userId);
                        
                        // 这里要添加针对Identity用户的订阅检查
                        var hasActiveSubscription = await _context.UserSubscriptions
                            .Where(us => us.ApplicationUserId == userId && 
                                   us.Status == "active" && 
                                   (us.EndDate == null || us.EndDate > DateTime.Now))
                            .AnyAsync();
                            
                        ViewBag.HasActiveSubscription = hasActiveSubscription;
                        
                        if (hasActiveSubscription)
                        {
                            var userSubscription = await _context.UserSubscriptions
                                .Where(us => us.ApplicationUserId == userId && 
                                       us.Status == "active" && 
                                       (us.EndDate == null || us.EndDate > DateTime.Now))
                                .OrderByDescending(us => us.EndDate)
                                .FirstOrDefaultAsync();
                                
                            if (userSubscription != null)
                            {
                                ViewBag.SubscriptionEndDate = userSubscription.EndDate ?? DateTime.Now.AddYears(100);
                            }
                        }
                    } catch (Exception ex) {
                        // 记录错误但不影响主流程
                        Console.WriteLine($"获取用户积分信息时出错: {ex.Message}");
                        ViewBag.TotalPoints = 0;
                        ViewBag.PointsValue = "$0.00";
                        ViewBag.HasCheckedIn = false;
                    }
                }
            }
        }
        else if (!string.IsNullOrEmpty(currentUser))
        {
            // 传统方式：从Session中获取用户ID
            userId = HttpContext.Session.GetString("UserId");
        }
        
        if (!string.IsNullOrEmpty(userId) && !isIdentityUser)
        {
            // 检查是传统用户ID（数字）
            if (int.TryParse(userId, out int legacyUserId))
            {
                // 传统用户 - 使用数字ID
                // Get total points
                var totalPoints = await _rewardService.GetUserTotalPointsAsync(legacyUserId);
                ViewBag.TotalPoints = totalPoints;
                ViewBag.PointsValue = (totalPoints / 100.0).ToString("C2");
                ViewBag.HasCheckedIn = await _rewardService.HasCheckedInTodayAsync(legacyUserId);
                
                // 注意：传统用户将不再检查订阅状态
                // 因为用户订阅表已经更新为使用ApplicationUserId
                ViewBag.HasActiveSubscription = false;
            }
        }
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Compare()
    {
        if (!User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Login", "Account");
        }
        
        var categories = _categoryRepository.GetAllCategories();
        var viewModel = new CompareViewModel
        {
            Categories = new SelectList(categories, "Id", "Name")
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Compare(CompareViewModel model)
    {
        if (!User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Login", "Account");
        }
        
        if (string.IsNullOrEmpty(model.Question) || model.SelectedModels == null || !model.SelectedModels.Any())
        {
            var categories = _categoryRepository.GetAllCategories();
            model.Categories = new SelectList(categories, "Id", "Name");
            return View(model);
        }

        // 创建用于调用AI微服务的HttpClient
        var httpClient = new HttpClient();
        var tasks = new Dictionary<string, Task<string>>();

        foreach (var modelName in model.SelectedModels)
        {
            // 对每个选择的模型，异步调用AI微服务
            tasks.Add(modelName, GetResponseFromAIService(httpClient, modelName, model.Question));
        }

        // 等待所有请求完成
        await Task.WhenAll(tasks.Values);
        
        // 创建问题记录
        var questionEntity = new Question
        {
            Content = model.Question,
            CategoryId = model.CategoryId,
            ApplicationUserId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null,
            CreatedAt = DateTime.Now
        };
        
        _context.Questions.Add(questionEntity);
        await _context.SaveChangesAsync();
        
        // 现在我们有了问题ID
        int questionId = questionEntity.Id;
        
        var viewModel = new CompareResultsViewModel
        {
            Question = model.Question,
            CategoryId = model.CategoryId,
            QuestionId = questionId,
            Gpt4Response = tasks.ContainsKey("gpt4") ? await tasks["gpt4"] : null,
            ClaudeResponse = tasks.ContainsKey("claude") ? await tasks["claude"] : null,
            DeepseekResponse = tasks.ContainsKey("deepseek") ? await tasks["deepseek"] : null,
            GeminiResponse = tasks.ContainsKey("gemini") ? await tasks["gemini"] : null,
            SelectedModels = model.SelectedModels
        };

        // 保存AI响应
        // 获取所有AI模型
        var models = await _context.AIModels.ToListAsync();
        
        // 保存每个AI响应
        if (viewModel.Gpt4Response != null)
        {
            var gpt4Model = models.FirstOrDefault(m => m.Name == "GPT-4");
            if (gpt4Model != null)
            {
                var response = new Response
                {
                    Content = viewModel.Gpt4Response,
                    QuestionId = questionId,
                    ModelId = gpt4Model.Id,
                    GeneratedAt = DateTime.Now
                };
                
                _context.Responses.Add(response);
                await _context.SaveChangesAsync();
                
                viewModel.Gpt4ResponseId = response.Id;
            }
        }
        
        if (viewModel.ClaudeResponse != null)
        {
            var claudeModel = models.FirstOrDefault(m => m.Name == "Claude 3.5 Sonnet");
            if (claudeModel != null)
            {
                var response = new Response
                {
                    Content = viewModel.ClaudeResponse,
                    QuestionId = questionId,
                    ModelId = claudeModel.Id,
                    GeneratedAt = DateTime.Now
                };
                
                _context.Responses.Add(response);
                await _context.SaveChangesAsync();
                
                viewModel.ClaudeResponseId = response.Id;
            }
        }
        
        if (viewModel.DeepseekResponse != null)
        {
            var deepseekModel = models.FirstOrDefault(m => m.Name == "DeepSeek V3");
            if (deepseekModel != null)
            {
                var response = new Response
                {
                    Content = viewModel.DeepseekResponse,
                    QuestionId = questionId,
                    ModelId = deepseekModel.Id,
                    GeneratedAt = DateTime.Now
                };
                
                _context.Responses.Add(response);
                await _context.SaveChangesAsync();
                
                viewModel.DeepseekResponseId = response.Id;
            }
        }
        
        if (viewModel.GeminiResponse != null)
        {
            var geminiModel = models.FirstOrDefault(m => m.Name == "Gemini Pro");
            if (geminiModel != null)
            {
                var response = new Response
                {
                    Content = viewModel.GeminiResponse,
                    QuestionId = questionId,
                    ModelId = geminiModel.Id,
                    GeneratedAt = DateTime.Now
                };
                
                _context.Responses.Add(response);
                await _context.SaveChangesAsync();
                
                viewModel.GeminiResponseId = response.Id;
            }
        }
        
        // 创建比较记录
        var comparison = new Comparison
        {
            Title = model.Question,
            QuestionId = questionEntity.Id,
            ApplicationUserId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null,
            CreatedAt = DateTime.Now
        };
        
        _context.Comparisons.Add(comparison);
        await _context.SaveChangesAsync();
        
        // 关联响应和比较
        if (viewModel.Gpt4ResponseId.HasValue)
        {
            _context.ComparisonResponses.Add(new ComparisonResponse
            {
                ComparisonId = comparison.Id,
                ResponseId = viewModel.Gpt4ResponseId.Value
            });
        }
        
        if (viewModel.ClaudeResponseId.HasValue)
        {
            _context.ComparisonResponses.Add(new ComparisonResponse
            {
                ComparisonId = comparison.Id,
                ResponseId = viewModel.ClaudeResponseId.Value
            });
        }
        
        if (viewModel.DeepseekResponseId.HasValue)
        {
            _context.ComparisonResponses.Add(new ComparisonResponse
            {
                ComparisonId = comparison.Id,
                ResponseId = viewModel.DeepseekResponseId.Value
            });
        }
        
        if (viewModel.GeminiResponseId.HasValue)
        {
            _context.ComparisonResponses.Add(new ComparisonResponse
            {
                ComparisonId = comparison.Id,
                ResponseId = viewModel.GeminiResponseId.Value
            });
        }
        
        await _context.SaveChangesAsync();

        return View("CompareResults", viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new AICompare.ViewModels.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    [HttpPost]
    public IActionResult SubmitRating(string modelId, int instruction, int truthful, int harmless, int useful)
    {

    return Json(new { success = true });
    }

    public async Task<IActionResult> CompareResults(int id)
    {
        try
        {
            // Get comparison record
            var comparison = await _context.Comparisons
                .Include(c => c.Question)
                .Include(c => c.ComparisonResponses)
                    .ThenInclude(cr => cr.Response)
                        .ThenInclude(r => r.Model)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comparison == null)
            {
                return NotFound();
            }

            // Create view model
            var viewModel = new CompareResultsViewModel
            {
                Question = comparison.Question.Content,
                QuestionId = comparison.Question.Id,  // Set question ID
                SelectedModels = new List<string>()
            };

            // Fill response data
            foreach (var cr in comparison.ComparisonResponses)
            {
                var response = cr.Response;
                var modelName = response.Model.Name.ToLower();

                if (modelName.Contains("gpt"))
                {
                    viewModel.Gpt4Response = response.Content;
                    viewModel.Gpt4ResponseId = response.Id;
                    viewModel.SelectedModels.Add("gpt4");
                }
                else if (modelName.Contains("claude"))
                {
                    viewModel.ClaudeResponse = response.Content;
                    viewModel.ClaudeResponseId = response.Id;
                    viewModel.SelectedModels.Add("claude");
                }
                else if (modelName.Contains("deepseek"))
                {
                    viewModel.DeepseekResponse = response.Content;
                    viewModel.DeepseekResponseId = response.Id;
                    viewModel.SelectedModels.Add("deepseek");
                }
                else if (modelName.Contains("gemini"))
                {
                    viewModel.GeminiResponse = response.Content;
                    viewModel.GeminiResponseId = response.Id;
                    viewModel.SelectedModels.Add("gemini");
                }
            }

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting comparison results");
            return RedirectToAction("Error", "Home");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CompareAjax([FromBody] AICompare.ViewModels.CompareAjaxRequest request)
    {
        if (!User.Identity.IsAuthenticated)
        {
            return Json(new { success = false, message = "请先登录后再使用此功能", requireLogin = true });
        }
        
        try
        {
            string question = request.Question;
            List<string> models = request.Models;
            
            if (string.IsNullOrEmpty(question))
            {
                return Json(new { success = false, message = "请输入问题" });
            }

            if (models == null || models.Count == 0)
            {
                return Json(new { success = false, message = "请至少选择一个AI模型" });
            }

            // 获取用户ID
            string userId = null;
            if (User.Identity.IsAuthenticated)
            {
                userId = _userManager.GetUserId(User);
            }

            // 获取所有分类
            var categories = _categoryRepository.GetAllCategories().ToList();
            if (categories.Count == 0)
            {
                // 如果没有分类，返回错误
                _logger.LogError("数据库中没有分类记录");
                return Json(new { success = false, message = "系统错误：没有可用的问题分类。请联系管理员。" });
            }

            // 使用第一个可用分类
            int categoryId = categories.First().Id;
            _logger.LogInformation($"使用分类ID: {categoryId}");

            // 创建用于调用AI微服务的HttpClient
            var httpClient = new HttpClient();
            var tasks = new Dictionary<string, Task<string>>();

            foreach (var modelName in models)
            {
                // 对每个选择的模型，异步调用AI微服务
                tasks.Add(modelName, GetResponseFromAIService(httpClient, modelName, question));
            }

            // 等待所有任务完成
            await Task.WhenAll(tasks.Values);

            // Create question record
            var questionEntity = new Question
            {
                Content = question,
                CategoryId = categoryId,
                ApplicationUserId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null,
                CreatedAt = DateTime.Now
            };

            // Save question
            _context.Questions.Add(questionEntity);
            _context.SaveChanges();

            // Create comparison record
            var comparisonEntity = new Comparison
            {
                Title = question,
                QuestionId = questionEntity.Id,
                ApplicationUserId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null,
                CreatedAt = DateTime.Now
            };

            _context.Comparisons.Add(comparisonEntity);
            _context.SaveChanges();

            // Save each AI model's response
            var modelMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "gpt4", "GPT-4" },
                { "claude", "Claude 3.5 Sonnet" },
                { "deepseek", "DeepSeek V3" },
                { "gemini", "Gemini Pro" }
            };

            foreach (var task in tasks)
            {
                var modelKey = task.Key;
                var modelName = modelMap.ContainsKey(modelKey) ? modelMap[modelKey] : modelKey;

                // Get model ID
                var model = _context.AIModels.FirstOrDefault(m => m.Name == modelName);
                if (model == null)
                {
                    _logger.LogWarning($"Model {modelName} does not exist, skipping response save");
                    continue;
                }

                // Create response record
                var responseEntity = new Response
                {
                    Content = await task.Value,
                    GeneratedAt = DateTime.Now,
                    QuestionId = questionEntity.Id,
                    ModelId = model.Id
                };

                _context.Responses.Add(responseEntity);
                _context.SaveChanges();

                // Create comparison response association
                var comparisonResponse = new ComparisonResponse
                {
                    ComparisonId = comparisonEntity.Id,
                    ResponseId = responseEntity.Id
                };

                _context.ComparisonResponses.Add(comparisonResponse);
                _context.SaveChanges();
            }

            return Json(new { success = true, comparisonId = comparisonEntity.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Comparison request failed");
            return Json(new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
        try
        {
            var categories = _categoryRepository.GetAllCategories().ToList();
            
            if (categories == null || !categories.Any())
            {
                return Json(new { success = false, message = "No category data found." });
            }
            
            var categoryList = categories.Select(c => new { id = c.Id, name = c.Name }).ToList();
            
            return Json(new { success = true, categories = categoryList });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting category data");
            return Json(new { success = false, message = $"Error getting category data: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CheckIn()
    {
        if (!User.Identity.IsAuthenticated)
        {
            return Json(new { success = false, message = "User not logged in" });
        }
        
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Json(new { success = false, message = "Unable to get user information" });
        }
        
        try {
            // 检查用户是否存在于奖励系统中
            var rewardsClient = HttpContext.RequestServices.GetRequiredService<RewardsAPIClient>();
            var userExists = await rewardsClient.UserExistsAsync(userId);
            
            if (!userExists) {
                // 获取当前用户信息
                var user = await _userManager.GetUserAsync(User);
                
                // 如果用户不存在，创建用户记录
                await rewardsClient.CreateUserAsync(userId, user.UserName, user.Email);
                Console.WriteLine($"为用户 {user.UserName} 创建了奖励系统记录");
            }
            
            // Check if already checked in
            if (await _rewardService.HasIdentityUserCheckedInTodayAsync(userId))
            {
                return Json(new { success = false, message = "You have already checked in today" });
            }
            
            // Add check-in points
            await _rewardService.AddIdentityUserRewardPointsAsync(userId, 50, "daily_checkin", "Daily check-in reward");
            
            // Get updated total points
            var totalPoints = await _rewardService.GetIdentityUserTotalPointsAsync(userId);
            
            return Json(new { 
                success = true, 
                message = "Check-in successful! +50 Points", 
                totalPoints = totalPoints,
                pointsValue = (totalPoints / 100.0).ToString("C2")
            });
        }
        catch (Exception ex) {
            Console.WriteLine($"签到过程中出错: {ex.Message}");
            return Json(new { success = false, message = "签到过程中出错，请稍后再试" });
        }
    }

    public IActionResult Trigger500Error()
    {
        // 故意抛出一个异常
        throw new Exception("This is a test exception to trigger a 500 error");
    }

    // 新增：从AI微服务获取响应的方法
    private async Task<string> GetResponseFromAIService(HttpClient client, string modelName, string prompt)
    {
        try 
        {
            // 创建请求体
            var requestData = new 
            { 
                prompt = prompt, 
                model = modelName 
            };
            
            // 发送请求到AI微服务
            // 注意: 使用真实部署的微服务地址
            var response = await client.PostAsJsonAsync("https://localhost:7001/api/ai/generate", requestData);
            
            // 确保请求成功
            response.EnsureSuccessStatusCode();
            
            // 解析响应
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            var result = JsonSerializer.Deserialize<ResponseDto>(jsonResponse, options);
            
            if (result != null && result.Success)
            {
                return result.Content ?? string.Empty;
            }
            else
            {
                string errorMessage = result?.Error ?? "未知错误";
                _logger.LogError("调用AI微服务失败: {Error}", errorMessage);
                return $"获取AI回复失败: {errorMessage}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调用AI微服务时发生异常");
            return $"获取AI回复失败: {ex.Message}";
        }
    }
    
    private class ResponseDto
    {
        public string Content { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
        public string Model { get; set; }
    }
}

