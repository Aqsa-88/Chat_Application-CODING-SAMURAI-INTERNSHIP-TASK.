using Elite_Services_Hub.Model;
using Elite_Services_Hub.ViewModel;

public static class ServiceMapper
{
    public static Service MapToEntity(ServicesViewModel vm)
    {
        return new Service
        {
            ServiceId = vm.ServiceId == Guid.Empty ? Guid.NewGuid() : vm.ServiceId,
            Title = vm.Title,
            Description = vm.Description,
            Price = vm.Price,
            Location = vm.Location,
            ApprovalReason = vm.ApprovalReason,
            IsActive = vm.IsActive,
            CreatedAt = vm.CreatedAt,
            AvailableDays = vm.AvailableDays,
            AccountNo = vm.AccountNo,
            ApprovedBy = vm.ApprovedBy,
            CategoryId = vm.CategoryId,
            ProviderId = vm.ProviderId,
            UnitId = vm.UnitId,
            ServiceStatusId = vm.StatusId,
           // ImagePath = vm.ImagePath
        };
    }

    public static void UpdateEntityFromViewModel(Service entity, ServicesViewModel vm)
    {
        entity.Title = vm.Title;
        entity.Description = vm.Description;
        entity.Price = vm.Price;
        entity.Location = vm.Location;
        entity.ApprovalReason = vm.ApprovalReason;
        entity.IsActive = vm.IsActive;
        entity.AvailableDays = vm.AvailableDays;
        entity.AccountNo = vm.AccountNo;
        entity.ApprovedBy = vm.ApprovedBy;
        entity.CategoryId = vm.CategoryId;
        entity.ProviderId = vm.ProviderId;
        entity.UnitId = vm.UnitId;
        entity.ServiceStatusId = vm.StatusId;
       // entity.ImagePath = vm.ImagePath;
    }
}
