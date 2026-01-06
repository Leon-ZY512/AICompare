using Data.Entities;
using System.Collections.Generic;

namespace Data.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        IEnumerable<Category> GetAllCategories();
        Category GetCategoryById(int id);
    }
} 