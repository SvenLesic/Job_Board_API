using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;

namespace Job_Board_API.Services.Interfaces
{
    public interface IJobListingService
    {
        Task<JobListingViewModel> CreateAsync(CreateJobListingBinding model, Guid employerId);
        Task DeleteAsync(Guid id, Guid employerId);
        Task<List<JobListingViewModel>> GetAllAsync();
        Task<JobListingViewModel> GetByIdAsync(Guid id);
        Task<List<JobListingViewModel>> GetMyListingAsync(Guid employerId);
        Task<JobListingViewModel> UpdateAsync(Guid id, CreateJobListingBinding model, Guid employerId);
    }
}