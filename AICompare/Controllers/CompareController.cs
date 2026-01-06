using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Data.Context;
using Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace AICompare.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompareController : ControllerBase
    {
        private readonly ILogger<CompareController> _logger;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompareController(
            ILogger<CompareController> logger,
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        [HttpPost("getResponse")]
        public async Task<IActionResult> GetResponse([FromBody] CompareRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Prompt) || string.IsNullOrEmpty(request.ModelName))
                {
                    return BadRequest(new { success = false, message = "请提供提示内容和模型名称" });
                }

                // 调用AI微服务
                using var httpClient = new HttpClient();
                var response = await httpClient.PostAsJsonAsync("https://localhost:7001/api/ai/generate", new
                {
                    prompt = request.Prompt,
                    model = request.ModelName
                });

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("调用AI微服务失败: 状态码={StatusCode}", (int)response.StatusCode);
                    return StatusCode(500, new { success = false, message = "调用AI服务失败" });
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<ResponseDto>(jsonResponse, options);

                if (result != null && result.Success)
                {
                    return Ok(new { success = true, response = result.Content });
                }
                else
                {
                    return StatusCode(500, new { success = false, message = result?.Error ?? "未知错误" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取AI响应时发生错误");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("CombineResponses")]
        public async Task<IActionResult> CombineResponses([FromBody] CombineRequestDto request)
        {
            try
            {
                int questionId = request.QuestionId;
                
                // 获取当前用户ID
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return BadRequest(new { success = false, message = "无法获取用户信息" });
                }
                
                // 检查用户是否有Premium权限
                var isPremium = await _userManager.IsInRoleAsync(user, "Premium");
                
                // 如果不是Premium角色，检查是否有活跃订阅
                if (!isPremium)
                {
                    var hasActiveSubscription = await _context.UserSubscriptions
                        .AnyAsync(us => us.ApplicationUserId == user.Id && 
                                us.Status == "active" && 
                                (us.EndDate == null || us.EndDate > DateTime.Now));
                    
                    if (!hasActiveSubscription)
                    {
                        return BadRequest(new { success = false, message = "此功能仅对Premium会员开放" });
                    }
                }
                
                // 获取问题的所有响应
                var responses = await _context.Responses
                    .Where(r => r.QuestionId == questionId)
                    .Include(r => r.Model)
                    .ToListAsync();
                    
                if (responses.Count == 0)
                {
                    return BadRequest(new { success = false, message = "未找到该问题的回答" });
                }
                
                // 获取问题内容
                var question = await _context.Questions
                    .FirstOrDefaultAsync(q => q.Id == questionId);
                    
                if (question == null)
                {
                    return BadRequest(new { success = false, message = "未找到问题" });
                }
                
                // 组合提示信息
                string prompt = $"以下是不同AI模型对问题：\"{question.Content}\"的回答。请分析这些回答，结合它们的优点，并提供一个更全面、更高质量的综合回答：\n\n";
                
                foreach (var response in responses)
                {
                    prompt += $"{response.Model.Name}的回答:\n{response.Content}\n\n";
                }
                
                prompt += "考虑以上所有回答，请提供一个更全面、更准确的综合回答:";
                
                // 调用AI微服务生成综合回答
                using var httpClient = new HttpClient();
                var serviceResponse = await httpClient.PostAsJsonAsync("https://localhost:7001/api/ai/generate", new
                {
                    prompt = prompt,
                    model = "gpt4" // 使用GPT-4进行综合分析
                });
                
                if (!serviceResponse.IsSuccessStatusCode)
                {
                    _logger.LogError("调用AI微服务失败: 状态码={StatusCode}", (int)serviceResponse.StatusCode);
                    return BadRequest(new { success = false, message = "生成综合回答时出错，请稍后再试" });
                }
                
                var jsonResponse = await serviceResponse.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                
                var result = JsonSerializer.Deserialize<ResponseDto>(jsonResponse, options);
                
                if (result != null && result.Success)
                {
                    return Ok(new { success = true, combinedResponse = result.Content });
                }
                else
                {
                    _logger.LogError("生成综合回答失败: {Error}", result?.Error ?? "未知错误");
                    return BadRequest(new { success = false, message = "生成综合回答失败，请稍后再试" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成综合回答时发生错误");
                return BadRequest(new { success = false, message = "处理请求时出错" });
            }
        }

        public class CompareRequest
        {
            public string Prompt { get; set; }
            public string ModelName { get; set; }
        }
        
        public class CombineRequestDto
        {
            public int QuestionId { get; set; }
        }
        
        private class ResponseDto
        {
            public string Content { get; set; }
            public bool Success { get; set; }
            public string Error { get; set; }
            public string Model { get; set; }
        }
    }
} 