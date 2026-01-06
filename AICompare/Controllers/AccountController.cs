using System;
using Data.Entities;
using AICompare.ViewModels;
using Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using AICompare.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;

namespace AICompare.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;
        private readonly IComparisonHistoryRepository _historyRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserService userService, 
            IComparisonHistoryRepository historyRepository,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userService = userService;
            _historyRepository = historyRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // Admin账户初始化，只有在开发环境中使用
        [HttpGet]
        public async Task<IActionResult> InitializeAdmin()
        {
            #if DEBUG
            // 检查Admin角色是否存在
            if(!await _roleManager.RoleExistsAsync("Admin"))
            {
                // 创建Admin角色
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 检查Premium角色是否存在
            if(!await _roleManager.RoleExistsAsync("Premium"))
            {
                // 创建Premium角色
                await _roleManager.CreateAsync(new IdentityRole("Premium"));
            }

            // 检查Admin用户是否存在
            var adminUser = await _userManager.FindByEmailAsync("admin@aicompare.com");
            if (adminUser == null)
            {
                // 创建Admin用户
                adminUser = new ApplicationUser
                {
                    UserName = "admin@aicompare.com",
                    Email = "admin@aicompare.com",
                    EmailConfirmed = true,
                    Gender = "其他",
                    City = "Admin City",
                    PostalCode = "000000"
                };

                var result = await _userManager.CreateAsync(adminUser, "Super$ecret7!");
                if (result.Succeeded)
                {
                    // 将用户添加到Admin角色
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    return Content("Admin用户已成功创建");
                }
                else
                {
                    return Content($"创建Admin用户失败: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

            return Content("Admin用户已存在");
            #else
            return NotFound();
            #endif
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Create Identity user
                var user = new ApplicationUser
                {
                    UserName = model.Name,
                    Email = model.Email,
                    EmailConfirmed = true, // Ensure email is confirmed
                    Gender = model.Gender, 
                    City = model.City,
                    PostalCode = model.PostalCode
                };

                // Create user
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // 将用户添加到默认角色
                    await _userManager.AddToRoleAsync(user, "User");
                    
                    // 在奖励微服务中创建用户并添加注册奖励
                    try
                    {
                        var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
                        await rewardsClient.CreateUserAsync(user.Id, user.UserName, user.Email, true);
                        Console.WriteLine($"用户 {user.UserName} 已成功创建，并已添加注册奖励");
                    }
                    catch (Exception ex)
                    {
                        // 记录错误但不影响注册流程
                        Console.WriteLine($"在奖励微服务中创建用户时出错: {ex.Message}");
                    }

                    // Auto-login user
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 先根据邮箱查找用户
                var user = await _userManager.FindByEmailAsync(model.Email);
                
                if (user != null)
                {
                    // 使用用户名登录
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        HttpContext.Session.SetString("CurrentUser", user.UserName);
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    // 尝试直接使用输入的邮箱作为用户名登录
                    var directResult = await _signInManager.PasswordSignInAsync(
                        model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                    
                    if (directResult.Succeeded)
                    {
                        var currentUser = await _userManager.FindByNameAsync(model.Email);
                        if (currentUser != null)
                        {
                            HttpContext.Session.SetString("CurrentUser", currentUser.UserName);
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
                
                ModelState.AddModelError(string.Empty, "登录失败，请检查邮箱和密码。");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            // Clear Identity login
            await _signInManager.SignOutAsync();
            
            // Clear session
            HttpContext.Session.Clear();
            
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> History()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }
            
            var comparisons = await _historyRepository.GetUserComparisonHistory(userId);
            
            // Convert data model to view model
            var viewModels = comparisons.Select(c => new ComparisonHistoryViewModel
            {
                Id = c.Id,
                Question = c.Question.Content,
                CreatedAt = c.CreatedAt,
                Responses = c.ComparisonResponses.Select(cr => new AIResponseSummary
                {
                    Id = cr.ResponseId,
                    ModelName = cr.Response.Model.Name,
                    Response = cr.Response.Content,
                    Rating = new AICompare.ViewModels.RatingSummary
                    {
                        InstructionScore = cr.Response.Ratings.FirstOrDefault(r => r.ApplicationUserId == userId)?.InstructionScore ?? 0,
                        TruthfulnessScore = cr.Response.Ratings.FirstOrDefault(r => r.ApplicationUserId == userId)?.TruthfulnessScore ?? 0,
                        HarmlessnessScore = cr.Response.Ratings.FirstOrDefault(r => r.ApplicationUserId == userId)?.HarmlessnessScore ?? 0,
                        UsefulnessScore = cr.Response.Ratings.FirstOrDefault(r => r.ApplicationUserId == userId)?.UsefulnessScore ?? 0
                    }
                }).ToList(),
                HasRatings = c.ComparisonResponses.Any(cr => cr.Response.Ratings.Any(r => r.ApplicationUserId == userId))
            }).ToList();
            
            return View(viewModels);
        }

        // 访问被拒绝页面
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // 检查用户是否为Premium
        protected async Task<bool> IsUserPremium()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    // 检查用户是否有Premium角色
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null && await _userManager.IsInRoleAsync(user, "Premium"))
                    {
                        return true;
                    }

                    // 检查用户是否有有效的Premium订阅
                    var subscriptions = await _userService.GetUserSubscriptionsAsync(userId);
                    return subscriptions.Any(s => 
                        s.Status == "active" && 
                        (s.EndDate == null || s.EndDate > DateTime.Now));
                }
            }
            return false;
        }

        // 查看管理员用户信息
        [HttpGet]
        public async Task<IActionResult> AdminInfo()
        {
            #if DEBUG
            // 查找Admin用户
            var adminUser = await _userManager.FindByEmailAsync("admin@aicompare.com");
            if (adminUser != null)
            {
                var roles = await _userManager.GetRolesAsync(adminUser);
                var info = new
                {
                    UserId = adminUser.Id,
                    UserName = adminUser.UserName,
                    Email = adminUser.Email,
                    Roles = string.Join(", ", roles)
                };
                return Json(info);
            }

            // 查找所有用户，看看是否有管理员
            var allUsers = await _userManager.Users.Take(10).ToListAsync();
            var usersInfo = new List<object>();
            
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                usersInfo.Add(new 
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = string.Join(", ", roles)
                });
            }
            
            return Json(new { Message = "Admin用户未找到", AllUsers = usersInfo });
            #else
            return NotFound();
            #endif
        }

        // 处理外部登录（如Google）
        [HttpPost]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
            // Request a redirect to the external login provider
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            // Handle error from external provider
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return View("Login");
            }

            // Get login info from external provider
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in with external login provider
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false);
            if (result.Succeeded)
            {
                // Update any authentication tokens
                await _signInManager.UpdateExternalAuthenticationTokensAsync(info);
                
                return LocalRedirect(returnUrl);
            }
            else if (result.IsLockedOut)
            {
                return RedirectToPage("./Lockout");
            }
            else
            {
                // Get email from claims
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                
                if (email != null)
                {
                    // Check if user with this email already exists
                    var user = await _userManager.FindByEmailAsync(email);

                    if (user == null)
                    {
                        // Create a new user without a password
                        user = new ApplicationUser
                        {
                            UserName = email,
                            Email = email,
                            EmailConfirmed = true,
                            Gender = string.Empty,
                            City = string.Empty,
                            PostalCode = string.Empty
                        };

                        var createResult = await _userManager.CreateAsync(user);
                        if (createResult.Succeeded)
                        {
                            // Add to default user role
                            await _userManager.AddToRoleAsync(user, "User");
                            
                            createResult = await _userManager.AddLoginAsync(user, info);
                            if (createResult.Succeeded)
                            {
                                await _signInManager.SignInAsync(user, isPersistent: false);
                                return LocalRedirect(returnUrl);
                            }
                        }
                        
                        foreach (var error in createResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                    else
                    {
                        // Add this login to the existing user
                        var addLoginResult = await _userManager.AddLoginAsync(user, info);
                        if (addLoginResult.Succeeded)
                        {
                            await _signInManager.SignInAsync(user, isPersistent: false);
                            return LocalRedirect(returnUrl);
                        }
                    }
                }
                
                ViewBag.ErrorMessage = "无法使用外部账号登录，请尝试其他方式";
                return View("Login");
            }
        }

        // 在用户更新Profile页面添加同步代码
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return NotFound();
                }

                // 更新用户信息
                user.UserName = model.Username;
                user.Gender = model.Gender;
                user.City = model.City;
                user.PostalCode = model.PostalCode;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    // 同步更新到奖励微服务
                    try
                    {
                        var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
                        await rewardsClient.UpdateUserAsync(user.Id, user.UserName, user.Email, user.EmailConfirmed);
                        Console.WriteLine($"用户 {user.UserName} 的信息已同步到奖励微服务");
                    }
                    catch (Exception ex)
                    {
                        // 记录错误但不影响主流程
                        Console.WriteLine($"同步用户信息到奖励微服务时出错: {ex.Message}");
                    }

                    return RedirectToAction("Profile");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
    }
}