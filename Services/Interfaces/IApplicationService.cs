using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;

namespace Job_Board_API.Services.Interfaces
{
    public interface IApplicationService
    {
        Task<ApplicationViewModel> CreateAsync(CreateApplicationBinding model, Guid candidateId);
        Task DeleteAsync(Guid id, Guid candidateId);
        Task<List<ApplicationViewModel>> GetByJobIdAsync(Guid jobId, Guid employerId);
        Task<List<ApplicationViewModel>> GetMyApplicationsAsync(Guid candidateId);
        Task<ApplicationViewModel> UpdateStatusAsync(Guid id, UpdateApplicationStatusBinding model, Guid employerId);
    }
}