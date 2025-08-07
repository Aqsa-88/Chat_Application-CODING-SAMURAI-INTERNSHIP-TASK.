using Elite_Services_Hub.Model;

using Elite_Services_Hub.Model;
using Elite_Services_Hub.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Elite_Services_Hub.Repository
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly ApplicationDbContext _context;
        public ServiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Service>> GetAllAsync()
        {
            return await _context.Services
                .Include(s => s.Category)
                .Include(s => s.Provider)
                .Include(s => s.PricingUnit)
                .Include(s => s.Servicestatus)
                .ToListAsync();
        }

        public async Task<Service> GetByIdAsync(Guid id)
        {
            return await _context.Services
                .Include(s => s.Category)
                .Include(s => s.Provider)
                .Include(s => s.PricingUnit)
                .Include(s => s.Servicestatus)
                .FirstOrDefaultAsync(s => s.ServiceId == id);
        }

        public async Task AddAsync(Service service)
        {
            await _context.Services.AddAsync(service);
        }

        public void Update(Service service)
        {
            _context.Services.Update(service);
        }

        public void Delete(Service service)
        {
            _context.Services.Remove(service);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }

}
