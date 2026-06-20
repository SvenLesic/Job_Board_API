using Job_Board_API.Shared.Model.ViewModel;

namespace Job_Board_API.Services.Interfaces
{
    public interface IAdminService
    {
        Task DeleteUserAsync(Guid id);
        Task<List<JobListingViewModel>> GetAllJobListingsAsync();
        Task<List<UserViewModel>> GetAllUserAsync();
        Task<JobListingViewModel> UpdateJobStatusAsync(Guid id, string status);
    }
}