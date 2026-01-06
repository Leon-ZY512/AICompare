using Microsoft.EntityFrameworkCore;
using Rewards.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Rewards.Domain.Interfaces
{
    public interface IRewardsDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Reward> Rewards { get; }
        DbSet<RewardType> RewardTypes { get; }
        
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
} 