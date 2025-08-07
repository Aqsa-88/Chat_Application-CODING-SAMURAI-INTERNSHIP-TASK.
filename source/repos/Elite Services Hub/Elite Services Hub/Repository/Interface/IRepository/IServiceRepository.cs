using Elite_Services_Hub.Model;

namespace Elite_Services_Hub.Repository.Interface.IRepository
{
    public interface IServiceRepository
    {
        Task<IEnumerable<Service>> GetAllAsync();
        Task<Service> GetByIdAsync(Guid id);
        Task AddAsync(Service service);
        void Update(Service service);
        void Delete(Service service);
        Task<bool> SaveChangesAsync();
    }
}
