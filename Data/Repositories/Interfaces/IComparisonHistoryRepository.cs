using Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Data.Repositories.Interfaces
{
    public interface IComparisonHistoryRepository : IRepository<Comparison>
    {
        Task<IEnumerable<Comparison>> GetComparisonHistory(string userId);
        Task<List<Comparison>> GetUserComparisonHistory(string userId);
    }
} 