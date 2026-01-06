using AICompare.ViewModels;
using Data.Context;
using Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AICompare.ViewComponents
{
    public class CombineResponsesViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CombineResponsesViewComponent(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(int questionId)
        {
            // 获取响应数量
            var responseCount = await _context.Responses
                .CountAsync(r => r.Question.Id == questionId);
                
            // 检查用户是否是Premium会员
            bool isPremiumUser = false;
            
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                if (user != null)
                {
                    isPremiumUser = await _userManager.IsInRoleAsync(user, "Premium") || 
                                   await _context.UserSubscriptions
                                       .AnyAsync(us => us.ApplicationUserId == user.Id && 
                                              us.Status == "active" && 
                                              (us.EndDate == null || us.EndDate > DateTime.Now));
                }
            }

            var model = new CombineResponsesViewModel
            {
                QuestionId = questionId,
                IsPremiumUser = isPremiumUser,
                ResponseCount = responseCount
            };
            
            return View(model);
        }
    }
} 