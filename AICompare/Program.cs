using Data.Context;
using Data.Repositories.Interfaces;
using Data.Repositories.Implementations;
using AICompare.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Data.Entities;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// 根据环境变量决定使用哪个环境配置
// builder.Environment.EnvironmentName = "Development";

// 配置文件加载
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// 获取数据库连接字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                      throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 数据库上下文配置 - 统一使用MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString),
        mysqlOptions =>
        {
            mysqlOptions.EnableRetryOnFailure(
                maxRetryCount: 10,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }
    )
);

// 配置数据保护以解决会话Cookie解密错误
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")))
    .SetApplicationName("AICompare");

// 在开发环境中启用额外调试功能
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();
    
    // 获取DbContext选项并启用敏感数据日志和详细错误
    var serviceProvider = builder.Services.BuildServiceProvider();
    var dbContextOptions = serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>();
    
    builder.Services.Remove(
        builder.Services.FirstOrDefault(descriptor =>
            descriptor.ServiceType == typeof(DbContextOptions<AppDbContext>)
        )
    );
    
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        var config = options.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString),
            mysqlOptions =>
            {
                mysqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            }
        );
        
        config.EnableSensitiveDataLogging();
        config.EnableDetailedErrors();
    });
}

// 配置Identity服务
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    // 配置密码
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    
    // 配置用户
    options.User.RequireUniqueEmail = true;
    
    // 配置锁定
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddRoleManager<RoleManager<IdentityRole>>();

// 添加Cookie策略设置
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Unspecified;
    options.OnAppendCookie = cookieContext =>
    {
        if (cookieContext.CookieOptions.SameSite == SameSiteMode.None)
        {
            cookieContext.CookieOptions.SameSite = SameSiteMode.Unspecified;
            cookieContext.CookieOptions.Secure = true;
        }
    };
});

// 身份验证配置
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.Lax;
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.CallbackPath = "/signin-google";
    options.CorrelationCookie.SameSite = SameSiteMode.Lax;
    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
});

// 注册自定义密码验证器
builder.Services.AddScoped<IPasswordValidator<ApplicationUser>, CustomPasswordValidator>();

// 配置Cookie
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout"; 
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
});

// 添加控制器和视图
builder.Services.AddControllersWithViews();

// 添加SignalR服务
builder.Services.AddSignalR();

// 注册后台服务
builder.Services.AddHostedService<AICompare.Services.StatsBackgroundService>();

// 注册服务和仓储
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<Data.Repositories.Interfaces.ICategoryRepository, Data.Repositories.Implementations.CategoryRepository>();
builder.Services.AddScoped<Data.Repositories.Interfaces.IRatingRepository, Data.Repositories.Implementations.RatingRepository>();
builder.Services.AddScoped<Data.Repositories.Interfaces.IComparisonHistoryRepository, Data.Repositories.Implementations.ComparisonHistoryRepository>();

// 添加奖励微服务客户端
builder.Services.AddHttpClient();
builder.Services.AddSingleton<Rewards.API.RewardsAPIClient>(sp => {
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["RewardsService:BaseUrl"];
    return new Rewards.API.RewardsAPIClient(baseUrl);
});

// 注册奖励服务适配器
builder.Services.AddScoped<RewardServiceAdapter>();

// 添加会话服务
builder.Services.AddDistributedMemoryCache(); 
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 应用数据库迁移并初始化角色和管理员账户
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // 应用迁移
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
        
        // 初始化角色和管理员
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        
        // 确保基本角色存在
        string[] roleNames = { "Admin", "Premium", "User" };
        
        foreach (var roleName in roleNames)
        {
            // 检查角色是否存在
            var roleExists = await roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                // 创建角色
                var role = new IdentityRole(roleName);
                var result = await roleManager.CreateAsync(role);
                
                if (!result.Succeeded)
                {
                    throw new Exception($"创建角色 {roleName} 失败: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
        
        // 确保Admin用户存在
        var adminEmail = "admin@aicompare.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Gender = "其他",
                City = "Admin City",
                PostalCode = "000000"
            };
            
            var result = await userManager.CreateAsync(adminUser, "Super$ecret7!");
            
            if (result.Succeeded)
            {
                // 将用户添加到Admin角色
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else
            {
                throw new Exception($"创建管理员用户失败: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // 确保用户在Admin角色中
            var isInAdminRole = await userManager.IsInRoleAsync(adminUser, "Admin");
            if (!isInAdminRole)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "数据库初始化过程中发生错误: {Message}", ex.Message);
        throw; // 重新抛出异常以便能看到详细错误
    }
}

// 配置HTTP请求管道
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseHsts(); // 启用HSTS
}

// app.UseHttpsRedirection(); // 注释掉HTTPS重定向，保持使用HTTP
app.UseStaticFiles();
app.UseRouting();

// 添加Cookie策略中间件
app.UseCookiePolicy();

// 启用身份验证和授权
app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

// 添加SignalR Hub映射
app.MapHub<AICompare.Hubs.StatsHub>("/statshub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();