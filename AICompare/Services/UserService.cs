using Data.Context;
using Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AICompare.Services
{
    public class UserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        
        public UserService(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        
        // Identity用户相关方法
        public IEnumerable<ApplicationUser> GetAllUsers()
        {
            return _userManager.Users.ToList();
        }
        
        public async Task<ApplicationUser> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }
        
        public async Task<ApplicationUser> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }
        
        // 用户问题相关
        public async Task<IEnumerable<Question>> GetUserQuestionsAsync(string userId)
        {
            return await _context.Questions
                .Where(q => q.ApplicationUserId == userId)
                .ToListAsync();
        }
        
        // 用户评分相关
        public async Task<IEnumerable<Rating>> GetUserRatingsAsync(string userId)
        {
            return await _context.Ratings
                .Where(r => r.ApplicationUserId == userId)
                .ToListAsync();
        }
        
        // 用户比较历史相关
        public async Task<IEnumerable<Comparison>> GetUserComparisonsAsync(string userId)
        {
            return await _context.Comparisons
                .Where(c => c.ApplicationUserId == userId)
                .ToListAsync();
        }
        
        // 用户积分相关
        public async Task<int> GetUserTotalPointsAsync(string userId)
        {
            return await _context.IdentityUserRewards
                .Where(r => r.UserId == userId)
                .SumAsync(r => r.Points);
        }
        
        // 用户订阅相关
        public async Task<IEnumerable<UserSubscription>> GetUserSubscriptionsAsync(string userId)
        {
            return await _context.UserSubscriptions
                .Where(us => us.ApplicationUserId == userId)
                .Include(us => us.Subscription)
                .ToListAsync();
        }
    }
} 