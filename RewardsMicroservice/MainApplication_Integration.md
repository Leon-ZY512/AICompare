# 将奖励微服务集成到主应用 (AICompare)

本文档说明如何将奖励微服务集成到AICompare主应用中。

## 步骤概述

1. 修改主应用配置
2. 注册奖励API客户端
3. 替换现有RewardService
4. 更新AccountController以创建用户和添加注册奖励
5. 更新RatingController以使用新的评分奖励
6. 更新RewardController以使用新的签到奖励
7. 数据迁移

## 1. 修改主应用配置

在AICompare项目的`appsettings.json`中添加奖励服务的配置：

```json
{
  "RewardsService": {
    "BaseUrl": "https://rewards-api.example.com/api"
  }
}
```

## 2. 注册奖励API客户端

在AICompare的`Program.cs`中注册奖励API客户端：

```csharp
// 添加奖励微服务客户端
builder.Services.AddSingleton<Rewards.API.RewardsAPIClient>(sp => {
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["RewardsService:BaseUrl"];
    return new Rewards.API.RewardsAPIClient(baseUrl);
});

// 移除原有的RewardService注册
// builder.Services.AddScoped<RewardService>();
```

## 3. 创建适配器服务

创建一个适配器服务，替代原有的RewardService：

```csharp
// AICompare/Services/RewardServiceAdapter.cs
using System;
using System.Threading.Tasks;
using Rewards.API;

namespace AICompare.Services
{
    public class RewardServiceAdapter
    {
        private readonly RewardsAPIClient _rewardsClient;

        public RewardServiceAdapter(RewardsAPIClient rewardsClient)
        {
            _rewardsClient = rewardsClient;
        }

        public async Task<int> GetIdentityUserTotalPointsAsync(string userId)
        {
            return await _rewardsClient.GetUserTotalPointsAsync(userId);
        }

        public async Task AddIdentityRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }

        public async Task<bool> HasIdentityUserCheckedInTodayAsync(string userId)
        {
            return await _rewardsClient.HasCheckedInTodayAsync(userId);
        }

        public async Task<(bool success, int points, string message)> ProcessDailyCheckinAsync(string userId)
        {
            return await _rewardsClient.ProcessDailyCheckinAsync(userId);
        }

        public async Task AddRatingRewardAsync(string userId, int responseId)
        {
            await _rewardsClient.AddRatingRewardAsync(userId, responseId);
        }
        
        // 兼容原有API
        public async Task<int> GetUserTotalPointsAsync(int userId)
        {
            return 0; // 不再支持传统用户
        }
        
        public async Task AddRewardPointsAsync(int userId, int points, string type, string description = null)
        {
            // 不再支持传统用户
            Console.WriteLine($"Attempted to add points for traditional user {userId}, but this user type is no longer supported");
        }
        
        public async Task AddRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }
        
        public async Task AddIdentityUserRewardPointsAsync(string userId, int points, string type, string description = null)
        {
            await _rewardsClient.AddRewardPointsAsync(userId, points, type, description);
        }
        
        public async Task<bool> HasCheckedInTodayAsync(int userId)
        {
            return false; // 不再支持传统用户
        }
    }
}
```

在`Program.cs`中注册适配器:

```csharp
builder.Services.AddScoped<RewardServiceAdapter>();
```

## 4. 更新AccountController以创建用户和添加注册奖励

修改`AccountController.cs`的Register操作，同步创建用户到奖励微服务：

```csharp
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
            var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
            await rewardsClient.CreateUserAsync(user.Id, user.UserName, user.Email, true);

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
```

## 5. 更新RatingController以使用新的评分奖励

修改`RatingController.cs`的SubmitRating方法：

```csharp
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
```

## 6. 更新RewardController以使用新的签到奖励

修改`RewardController.cs`的DailyCheckin方法：

```csharp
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
                var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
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
```

## 7. 更新HomeController以显示用户积分

修改`HomeController.cs`中显示用户积分的代码：

```csharp
// 获取Identity用户的积分
var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
var totalPoints = await rewardsClient.GetUserTotalPointsAsync(userId);
ViewBag.TotalPoints = totalPoints;
ViewBag.PointsValue = (totalPoints / 100.0).ToString("C2");
ViewBag.HasCheckedIn = await rewardsClient.HasCheckedInTodayAsync(userId);
```

## 8. 数据迁移

### 8.1 创建用户数据迁移脚本

将主应用中的用户数据迁移到奖励微服务数据库：

```sql
-- 迁移用户数据
INSERT INTO rewards_db.users (id, username, email, created_at, is_active)
SELECT Id, UserName, Email, CreatedAt, 1
FROM aicompare_db.AspNetUsers;
```

### 8.2 创建积分数据迁移脚本

将主应用中的积分数据迁移到奖励微服务数据库：

```sql
-- 迁移积分数据
INSERT INTO rewards_db.rewards (user_id, points, type, description, created_at, is_active)
SELECT user_id, points, type, description, created_at, 1
FROM aicompare_db.identity_user_rewards;
```

## 9. 用户管理

当用户信息在主应用中发生变化时，需要同步到奖励微服务：

### 9.1 更新用户信息

在主应用更新用户信息时，同步更新到奖励微服务：

```csharp
// 在用户信息更新后
var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
await rewardsClient.UpdateUserAsync(user.Id, user.UserName, user.Email, user.EmailConfirmed);
```

### 9.2 停用用户

在主应用停用用户时，同步停用奖励微服务中的用户：

```csharp
// 在用户停用后
var rewardsClient = HttpContext.RequestServices.GetRequiredService<Rewards.API.RewardsAPIClient>();
await rewardsClient.DeactivateUserAsync(user.Id);
``` 