using Elite_Services_Hub.Mapper;
using Elite_Services_Hub.Repository.Interface.IRepository;
using Elite_Services_Hub.Services.Interface.IService;
using Elite_Services_Hub.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Elite_Services_Hub.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _repo;
        private readonly IWebHostEnvironment _env;

        public ServiceService(IServiceRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        public async Task<IEnumerable<ServicesViewModel>> GetAllServicesAsync()
        {
            var services = await _repo.GetAllAsync();
            return services.Select(s => new ServicesViewModel
            {
                ServiceId = s.ServiceId,
                Title = s.Title,
                Description = s.Description,
                Price = s.Price,
                Location = s.Location,
                ApprovalReason = s.ApprovalReason,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                AvailableDays = s.AvailableDays,
                AccountNo = s.AccountNo,
                ApprovedBy = s.ApprovedBy,
                CategoryId = s.CategoryId,
                ProviderId = s.ProviderId,
                UnitId = s.UnitId,
                StatusId = s.ServiceStatusId,
              //  ImagePath = s.ImagePath,
            });
        }

        public async Task<ServicesViewModel> GetServiceByIdAsync(Guid id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return null;

            return new ServicesViewModel
            {
                ServiceId = s.ServiceId,
                Title = s.Title,
                Description = s.Description,
                Price = s.Price,
                Location = s.Location,
                ApprovalReason = s.ApprovalReason,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                AvailableDays = s.AvailableDays,
                AccountNo = s.AccountNo,
                ApprovedBy = s.ApprovedBy,
                CategoryId = s.CategoryId,
                ProviderId = s.ProviderId,
                UnitId = s.UnitId,
                StatusId = s.ServiceStatusId,
               // ImagePath = s.ImagePath,
            };
        }

        public async Task<bool> CreateServiceAsync(ServicesViewModel model)
        {
            var entity = ServiceMapper.MapToEntity(model);
            await _repo.AddAsync(entity);
            return await _repo.SaveChangesAsync();
        }

        public async Task<bool> UpdateServiceAsync([FromForm]Guid id, ServicesViewModel model)
        {
            var service = await _repo.GetByIdAsync(id);
            if (service == null) return false;

            ServiceMapper.UpdateEntityFromViewModel(service, model);
            _repo.Update(service);
            return await _repo.SaveChangesAsync();
        }

        public async Task<string> UploadImageAsync(Guid serviceId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "services");

            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            string fileName = $"{serviceId}_{Path.GetFileName(file.FileName)}";
            string filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string relativePath = Path.Combine("uploads", "services", fileName).Replace("\\", "/");

            // 🔧 Save the path in DB
            var service = await _repo.GetByIdAsync(serviceId);
            if (service != null)
            {
                service.ImagePath = relativePath;
                _repo.Update(service);
                await _repo.SaveChangesAsync();
            }

            return relativePath;
        }



        public async Task<bool> ApproveServiceAsync(Guid serviceId, Guid adminId, string reason)
        {
            var service = await _repo.GetByIdAsync(serviceId);
            if (service == null) return false;

            service.ApprovedBy = adminId;
            service.ApprovalReason = reason;
            service.IsActive = true;

            _repo.Update(service);
            return await _repo.SaveChangesAsync();
        }

        public async Task<bool> DeleteServiceAsync(Guid id)
        {
            var service = await _repo.GetByIdAsync(id);
            if (service == null) return false;

            _repo.Delete(service);
            return await _repo.SaveChangesAsync();
        }
    }
}