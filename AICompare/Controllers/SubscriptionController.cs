using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Data.Entities;
using Data.Context;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace AICompare.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SubscriptionController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            bool hasActiveSubscription = false;
            DateTime? subscriptionEndDate = null;
            
            // Get current Identity user ID
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                // Get user current subscription status
                var activeSubscription = await _context.UserSubscriptions
                    .Where(us => us.ApplicationUserId == user.Id && 
                           us.Status == "active" && 
                           (us.EndDate == null || us.EndDate > DateTime.Now))
                    .OrderByDescending(us => us.EndDate)
                    .FirstOrDefaultAsync();

                hasActiveSubscription = activeSubscription != null;
                subscriptionEndDate = activeSubscription?.EndDate;
            }

            ViewBag.HasActiveSubscription = hasActiveSubscription;
            ViewBag.SubscriptionEndDate = subscriptionEndDate;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string plan)
        {
            // Check if user is logged in
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            // If no valid plan parameter is provided, use Premium by default
            if (string.IsNullOrEmpty(plan))
            {
                plan = "Premium";
                Console.WriteLine($"Using default subscription plan: {plan}");
            }
            
            // Get current identity user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 使用ProcessSubscription处理订阅
            bool success = await ProcessSubscription(plan, user.Id);
            if (success)
            {
                TempData["SubscriptionSuccess"] = true;
                TempData["SubscriptionRenewed"] = false;
                
                // 获取订阅结束日期
                var subscription = await _context.UserSubscriptions
                    .Where(us => us.ApplicationUserId == user.Id && us.Status == "active")
                    .OrderByDescending(us => us.EndDate)
                    .FirstOrDefaultAsync();
                
                if (subscription != null)
                {
                    TempData["SubscriptionEndDate"] = subscription.EndDate?.ToString("yyyy-MM-dd");
                }
                
                // 首次订阅跳转到成功页面
                return RedirectToAction("Success");
            }
            else
            {
                TempData["ErrorMessage"] = "An error occurred while processing the subscription, please try again later.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Subscribe()
        {
            // 对于GET请求，如果用户未登录，则重定向到登录页面
            if (!User.Identity.IsAuthenticated)
            {
                TempData["ReturnUrl"] = "/Subscription/Index";
                return RedirectToAction("Login", "Account");
            }
            
            // 如果用户已登录，则重定向到订阅页面
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Success()
        {
            if (TempData["SubscriptionSuccess"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListAll()
        {
            try
            {
                // Query directly from the database
                var subscriptions = await _context.Subscriptions.ToListAsync();
                
                // Return simple text result
                var result = new System.Text.StringBuilder();
                result.AppendLine($"Found {subscriptions.Count} subscription plans");
                
                foreach (var sub in subscriptions)
                {
                    result.AppendLine($"ID: {sub.Id}, Name: {sub.Name}, Price: {sub.Price}, Duration: {sub.Duration} days");
                }
                
                return Content(result.ToString(), "text/plain");
            }
            catch (Exception ex)
            {
                return Content($"Error querying subscription plans: {ex.Message}", "text/plain");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListAllAdo()
        {
            try
            {
                // Use ADO.NET directly to query the database
                var result = new System.Text.StringBuilder();
                
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT * FROM subscription";
                        
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var count = 0;
                            
                            while (await reader.ReadAsync())
                            {
                                count++;
                                var id = reader.GetInt32(0);  // Id
                                var name = reader.GetString(1);  // Name
                                var price = reader.GetDecimal(2);  // Price
                                var duration = reader.GetInt32(3);  // Duration
                                var features = reader.GetString(4);  // Features
                                var isActive = reader.GetBoolean(5);  // IsActive
                                
                                result.AppendLine($"ID: {id}, Name: {name}, Price: {price}, Duration: {duration} days, Features: {features}, IsActive: {isActive}");
                            }
                            
                            result.Insert(0, $"Found {count} subscription plans using ADO.NET\n");
                        }
                    }
                }
                
                return Content(result.ToString(), "text/plain");
            }
            catch (Exception ex)
            {
                return Content($"Error querying subscription plans using ADO.NET: {ex.Message}", "text/plain");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListAllRawSql()
        {
            try
            {
                var result = new System.Text.StringBuilder();
                
                // Use EF Core's raw SQL query
                var subscriptions = await _context.Subscriptions
                    .FromSqlRaw("SELECT * FROM subscription")
                    .ToListAsync();
                
                result.AppendLine($"Found {subscriptions.Count} subscription plans using raw SQL\n");
                
                foreach (var sub in subscriptions)
                {
                    result.AppendLine($"ID: {sub.Id}, Name: {sub.Name}, Price: {sub.Price}, Duration: {sub.Duration} days, Features: {sub.Features}, IsActive: {sub.IsActive}");
                }
                
                // Add SQL logging
                result.AppendLine("\n--- EF Core Query ---");
                var query = _context.Subscriptions.AsQueryable();
                
                // Get execution plan and display SQL
                var cmd = _context.Subscriptions.ToQueryString();
                result.AppendLine($"Generated SQL: {cmd}");
                
                // Get all query logs
                result.AppendLine("\n--- EF Core GetAll() Query ---");
                var allSubs = await query.ToListAsync();
                result.AppendLine($"Query result: {allSubs.Count} subscriptions");
                
                return Content(result.ToString(), "text/plain");
            }
            catch (Exception ex)
            {
                return Content($"Error querying subscription plans using raw SQL: {ex.Message}\n{ex.StackTrace}", "text/plain");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelSubscription()
        {
            // Check if user is logged in
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }
            
            // Get current identity user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            
            try
            {
                // Find user's current active subscription
                var activeSubscription = await _context.UserSubscriptions
                    .Where(us => us.ApplicationUserId == user.Id && 
                           us.Status == "active" && 
                           (us.EndDate == null || us.EndDate > DateTime.Now))
                    .OrderByDescending(us => us.EndDate)
                    .FirstOrDefaultAsync();
                
                if (activeSubscription == null)
                {
                    TempData["ErrorMessage"] = "You do not have an active subscription to cancel.";
                    return RedirectToAction("Index");
                }
                
                // Update subscription status to cancelled
                activeSubscription.Status = "cancelled";
                await _context.SaveChangesAsync();
                
                // 如果立即移除Premium角色权限，则可以在这里执行
                // 通常当前订阅期结束前仍然保留Premium权限
                // 但如果需要立即移除权限：
                // await _userManager.RemoveFromRoleAsync(user, "Premium");
                
                TempData["SuccessMessage"] = "Your subscription has been successfully cancelled. You can still use Premium features until the end of your current subscription period.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while cancelling the subscription, please try again later.";
                return RedirectToAction("Index");
            }
        }

        public IActionResult Cancel()
        {
            return RedirectToAction("Index", "Home");
        }

        // Handle Webhook to update subscription status
        private async Task UpdateSubscriptionStatus(string subscriptionId, string status, DateTime? endDate = null)
        {
            // Since we no longer use ExternalSubscriptionId, we need to use a different way to query
            // We can use subscription ID or user ID to query
            
            // Here we assume subscriptionId is actually the ID of the user's subscription
            int subId;
            if (int.TryParse(subscriptionId, out subId))
            {
                var subscription = await _context.UserSubscriptions
                    .FirstOrDefaultAsync(s => s.Id == subId);
                    
                if (subscription != null)
                {
                    subscription.Status = status;
                    if (endDate.HasValue)
                    {
                        subscription.EndDate = endDate;
                    }
                    
                    await _context.SaveChangesAsync();
                }
            }
        }

        // 处理订阅购买
        private async Task<bool> ProcessSubscription(string plan, string userId)
        {
            try
            {
                // 获取订阅类型
                var subscription = await _context.Subscriptions
                    .FirstOrDefaultAsync(s => s.Name.ToLower() == plan.ToLower());

                if (subscription == null)
                    return false;

                // 计算结束日期（基于订阅类型）
                DateTime? endDate = null;
                if (subscription.Duration > 0)
                {
                    endDate = DateTime.Now.AddDays(subscription.Duration);
                }

                // 创建用户订阅记录
                var userSubscription = new UserSubscription
                {
                    ApplicationUserId = userId,
                    SubscriptionId = subscription.Id,
                    Status = "active",
                    StartDate = DateTime.Now,
                    EndDate = endDate
                };

                await _context.UserSubscriptions.AddAsync(userSubscription);
                await _context.SaveChangesAsync();

                // 添加用户到Premium角色
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    // 检查Premium角色是否存在
                    if (!await _roleManager.RoleExistsAsync("Premium"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("Premium"));
                    }
                    
                    // 如果用户还不是Premium角色，则添加
                    if (!await _userManager.IsInRoleAsync(user, "Premium"))
                    {
                        await _userManager.AddToRoleAsync(user, "Premium");
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 添加一个新方法，用于同步所有用户的Premium角色
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SyncPremiumRoles()
        {
            try
            {
                // 获取所有有活跃订阅的用户ID
                var usersWithActiveSubscriptions = await _context.UserSubscriptions
                    .Where(us => us.Status == "active" && 
                           (us.EndDate == null || us.EndDate > DateTime.Now))
                    .Select(us => us.ApplicationUserId)
                    .Distinct()
                    .ToListAsync();
                
                // 确保Premium角色存在
                if (!await _roleManager.RoleExistsAsync("Premium"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Premium"));
                }
                
                int addedToRole = 0;
                int alreadyInRole = 0;
                
                // 将所有有活跃订阅的用户添加到Premium角色
                foreach (var userId in usersWithActiveSubscriptions)
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        if (!await _userManager.IsInRoleAsync(user, "Premium"))
                        {
                            await _userManager.AddToRoleAsync(user, "Premium");
                            addedToRole++;
                        }
                        else
                        {
                            alreadyInRole++;
                        }
                    }
                }
                
                // 查找Premium角色但没有活跃订阅的用户
                var premiumRoleId = (await _roleManager.FindByNameAsync("Premium"))?.Id;
                if (!string.IsNullOrEmpty(premiumRoleId))
                {
                    var usersInPremiumRole = await _context.UserRoles
                        .Where(ur => ur.RoleId == premiumRoleId)
                        .Select(ur => ur.UserId)
                        .ToListAsync();
                    
                    var usersToRemoveFromRole = usersInPremiumRole
                        .Except(usersWithActiveSubscriptions)
                        .ToList();
                    
                    int removedFromRole = 0;
                    
                    // 将没有活跃订阅的用户从Premium角色中移除
                    foreach (var userId in usersToRemoveFromRole)
                    {
                        var user = await _userManager.FindByIdAsync(userId);
                        if (user != null)
                        {
                            await _userManager.RemoveFromRoleAsync(user, "Premium");
                            removedFromRole++;
                        }
                    }
                    
                    return Content($"Sync completed: {addedToRole} users added to Premium role, {alreadyInRole} users already in role, {removedFromRole} users removed from role");
                }
                
                return Content($"Sync completed: {addedToRole} users added to Premium role, {alreadyInRole} users already in role");
            }
            catch (Exception ex)
            {
                return Content($"Error occurred during sync: {ex.Message}");
            }
        }

        // 临时方法：为当前用户分配Premium角色
        [HttpGet]
        public async Task<IActionResult> AssignPremiumRole()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }
            
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Content("无法获取当前用户信息");
                }
                
                // 检查用户是否已有活跃订阅
                var hasActiveSubscription = await _context.UserSubscriptions
                    .AnyAsync(us => us.ApplicationUserId == user.Id && 
                             us.Status == "active" && 
                             (us.EndDate == null || us.EndDate > DateTime.Now));
                
                if (!hasActiveSubscription)
                {
                    return Content("You don't have an active subscription, unable to assign Premium role");
                }
                
                // 确保Premium角色存在
                var premiumRole = await _roleManager.FindByNameAsync("Premium");
                if (premiumRole == null)
                {
                    // 创建Premium角色
                    var createResult = await _roleManager.CreateAsync(new IdentityRole("Premium"));
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                        return Content($"无法创建Premium角色: {errors}");
                    }
                    
                    // 再次获取刚创建的角色
                    premiumRole = await _roleManager.FindByNameAsync("Premium");
                    if (premiumRole == null)
                    {
                        return Content("创建Premium角色后无法找到它，请联系管理员");
                    }
                }
                
                // 检查用户是否已在Premium角色中
                if (await _userManager.IsInRoleAsync(user, premiumRole.Name))
                {
                    return Content("You already have the Premium role");
                }
                
                // 将用户添加到Premium角色
                var result = await _userManager.AddToRoleAsync(user, premiumRole.Name);
                
                if (result.Succeeded)
                {
                    return Content($"Successfully assigned Premium role to you, now you can use all Premium features. Role ID: {premiumRole.Id}");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return Content($"Failed to assign role: {errors}");
                }
            }
            catch (Exception ex)
            {
                return Content($"An error occurred processing your request: {ex.Message}");
            }
        }
    }
} 