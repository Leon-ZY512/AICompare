using Microsoft.AspNetCore.Mvc;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AICompare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            // Get statistics data
            var modelCount = await _context.AIModels.CountAsync();
            var comparisonCount = await _context.Comparisons.CountAsync();
            var userCount = await _context.Users.CountAsync();
            var ratingCount = await _context.Ratings.CountAsync();

            return Ok(new
            {
                models = modelCount,
                comparisons = comparisonCount,
                users = userCount,
                ratings = ratingCount,
                timestamp = System.DateTime.Now
            });
        }
    }
} 