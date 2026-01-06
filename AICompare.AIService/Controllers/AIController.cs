using AICompare.AIService.Models;
using AICompare.AIService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AICompare.AIService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly ILogger<AIController> _logger;

        public AIController(IAIService aiService, ILogger<AIController> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        /// <summary>
        /// 获取AI回答
        /// </summary>
        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] AIRequestModel request)
        {
            if (string.IsNullOrEmpty(request.Prompt))
            {
                return BadRequest(new AIResponseModel
                {
                    Success = false,
                    Error = "提示内容不能为空"
                });
            }

            if (string.IsNullOrEmpty(request.Model))
            {
                return BadRequest(new AIResponseModel
                {
                    Success = false,
                    Error = "必须指定AI模型"
                });
            }

            try
            {
                _logger.LogInformation("收到AI生成请求: 模型={Model}, 内容长度={Length}", 
                    request.Model, request.Prompt.Length);

                var response = await _aiService.GetResponseAsync(request.Prompt, request.Model);

                _logger.LogInformation("成功生成AI回复: 模型={Model}, 回复长度={Length}", 
                    request.Model, response.Length);

                return Ok(new AIResponseModel
                {
                    Content = response,
                    Success = true,
                    Model = request.Model
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI生成请求失败: 模型={Model}", request.Model);

                return StatusCode(500, new AIResponseModel
                {
                    Success = false,
                    Error = $"生成回复时发生错误: {ex.Message}",
                    Model = request.Model
                });
            }
        }

        /// <summary>
        /// 健康检查
        /// </summary>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
    }
} 