using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rewards.Domain.Entities;
using Rewards.Domain.Interfaces;

namespace Rewards.Domain.Services
{
    public class UserService
    {
        private readonly IRewardsDbContext _context;

        public UserService(IRewardsDbContext context)
        {
            _context = context;
        }
        
        /// <summary>
        /// 获取用户信息
        /// </summary>
        public async Task<User> GetUserAsync(string userId)
        {
            return await _context.Users.FindAsync(userId);
        }
        
        /// <summary>
        /// 创建新用户
        /// </summary>
        public async Task CreateUserAsync(User user)
        {
            if (await _context.Users.AnyAsync(u => u.Id == user.Id))
                throw new Exception($"用户ID '{user.Id}' 已存在");
                
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                throw new Exception($"邮箱 '{user.Email}' 已被使用");
                
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
        
        /// <summary>
        /// 更新用户信息
        /// </summary>
        public async Task UpdateUserAsync(User user)
        {
            var existingUser = await _context.Users.FindAsync(user.Id);
            if (existingUser == null)
                throw new Exception($"用户ID '{user.Id}' 不存在");
                
            // 如果要更改邮箱，检查是否已被占用
            if (user.Email != existingUser.Email && 
                await _context.Users.AnyAsync(u => u.Email == user.Email && u.Id != user.Id))
                throw new Exception($"邮箱 '{user.Email}' 已被使用");
                
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.IsActive = user.IsActive;
            
            await _context.SaveChangesAsync();
        }
        
        /// <summary>
        /// 停用用户
        /// </summary>
        public async Task DeactivateUserAsync(string userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }
        
        /// <summary>
        /// 检查用户是否存在
        /// </summary>
        public async Task<bool> UserExistsAsync(string userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId);
        }
        
        /// <summary>
        /// 检查用户是否激活
        /// </summary>
        public async Task<bool> IsUserActiveAsync(string userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user != null && user.IsActive;
        }
    }
} 