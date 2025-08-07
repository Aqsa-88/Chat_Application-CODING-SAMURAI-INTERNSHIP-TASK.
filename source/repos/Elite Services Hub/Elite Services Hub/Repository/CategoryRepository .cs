using Elite_Services_Hub.Model;

using Microsoft.EntityFrameworkCore;
using Elite_Services_Hub.Repository.Interface.IRepository;

namespace Elite_Services_Hub.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() => await _context.Categories.Include(x => x.Services).ToListAsync();

        public async Task<Category> GetByIdAsync(Guid id) => await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

        public async Task AddAsync(Category category)
        {
           category.CategoryId = Guid.NewGuid(); // 🆕 Assign new GUID before adding
           await _context.Categories.AddAsync(category);
        }


        public void Update(Category category) => _context.Categories.Update(category);

        public void Delete(Category category) => _context.Categories.Remove(category);

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
    }
}
