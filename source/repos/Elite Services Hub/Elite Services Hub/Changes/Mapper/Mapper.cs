namespace Elite_Services_Hub.Changes
{
    public class Mapper
    {
        public static Elite_Services_Hub.Model.ApplicationUser MapToApplicationUser(Elite_Services_Hub.ViewModel.ApplicationuserViewModel viewModel)
        {
            return new Elite_Services_Hub.Model.ApplicationUser
            {
               // UserId = Guid.NewGuid().ToString(),
                Name = viewModel.Name,
               // Password = viewModel.Password,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                LastActive = viewModel.LastActive,
                ProfilePicture = viewModel.ProfilePicture,
                ApplicationUserTypeId = viewModel.ApplicationUserTypeId,
                ApplicationUserStatusId = viewModel.ApplicationUserStatusId
            };
        }
    }
}
