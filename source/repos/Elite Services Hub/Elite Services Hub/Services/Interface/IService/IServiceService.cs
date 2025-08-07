using Elite_Services_Hub.ViewModel;

public interface IServiceService
{
    Task<IEnumerable<ServicesViewModel>> GetAllServicesAsync();
    Task<ServicesViewModel> GetServiceByIdAsync(Guid id);
    Task<bool> CreateServiceAsync(ServicesViewModel model);
    Task<bool> UpdateServiceAsync(Guid id, ServicesViewModel model);
    // Task<bool> UploadImageAsync(Guid serviceId, IFormFile file);
    Task<string> UploadImageAsync(Guid serviceId, IFormFile file);

    Task<bool> ApproveServiceAsync(Guid serviceId, Guid adminId, string reason);
    Task<bool> DeleteServiceAsync(Guid id);
}
