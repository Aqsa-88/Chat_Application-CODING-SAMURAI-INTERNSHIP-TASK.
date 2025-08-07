using Elite_Services_Hub.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Elite_Services_Hub.Repository.Interface.IRepository
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(Guid id);
        Task AddAsync(Category category);
        void Update(Category category);
        void Delete(Category category);
        Task<bool> SaveChangesAsync();
    }
}
