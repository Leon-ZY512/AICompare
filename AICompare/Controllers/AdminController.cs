using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AICompare.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // 用户管理 - 停用用户
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            // 停用用户 (在此示例中，通过更改EmailConfirmed标志)
            user.EmailConfirmed = false;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // 同步到奖励微服务
                try
                {
                    var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
                    await rewardsClient.DeactivateUserAsync(user.Id);
                    Console.WriteLine($"用户 {user.UserName} 已在奖励微服务中停用");
                }
                catch (Exception ex)
                {
                    // 记录错误但不影响主流程
                    Console.WriteLine($"在奖励微服务中停用用户时出错: {ex.Message}");
                }

                return RedirectToAction("UserManagement");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return RedirectToAction("UserManagement");
        }
    }
} 