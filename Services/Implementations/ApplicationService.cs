using Job_Board_API.Context;
using Job_Board_API.Models.Dbo;
using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Job_Board_API.Services.Implementations
{
    public class ApplicationService : IApplicationService
    {
        private readonly ApplicationDbContext dbContext;

        public ApplicationService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ApplicationViewModel> CreateAsync(CreateApplicationBinding model, Guid candidateId)
        {

            var existing = await dbContext.Applications
                .FirstOrDefaultAsync(a => a.CandidateId == candidateId
                    && a.JobListingId == model.JobListingId);

            if (existing != null)
                throw new Exception("You have already applied for this job");

            var application = new Models.Dbo.Application
            {
                Id = Guid.NewGuid(),
                CandidateId = candidateId,
                JobListingId = model.JobListingId,
                CoverLetter = model.CoverLetter,
                Status = "Pending",
                AppliedAt = DateTime.UtcNow
            };

            dbContext.Applications.Add(application);
            await dbContext.SaveChangesAsync();

            return MapToViewModel(application);
        }
        public async Task<List<ApplicationViewModel>> GetMyApplicationsAsync(Guid candidateId)
        {
            return await dbContext.Applications
                .Where(a => a.CandidateId == candidateId)
                .Select(a => MapToViewModel(a))
                .ToListAsync();

        }
        public async Task DeleteAsync(Guid id, Guid candidateId)
        {
            var application = await dbContext.Applications.FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
            {
                throw new Exception("Application not found");

            }
            if (application.CandidateId != candidateId)
            {
                throw new Exception("You are not authorized to withdraw this application");
            }
            dbContext.Applications.Remove(application);
            await dbContext.SaveChangesAsync();
        }
        public async Task<List<ApplicationViewModel>> GetByJobIdAsync(Guid jobId, Guid employerId)
        {

            var job = await dbContext.JobListings
                .FirstOrDefaultAsync(j => j.Id == jobId);

            if (job == null)
                throw new Exception("Job listing not found");

            if (job.EmployerId != employerId)
                throw new Exception("You are not authorized to view these applications");

            return await dbContext.Applications
                .Where(a => a.JobListingId == jobId)
                .Select(a => MapToViewModel(a))
                .ToListAsync();
        }
        public async Task<ApplicationViewModel> UpdateStatusAsync(Guid id, UpdateApplicationStatusBinding model, Guid employerId)
        {
            var application = await dbContext.Applications
                .Include(a => a.JobListing)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
                throw new Exception("Application not found");

            if (application.JobListing.EmployerId != employerId)
                throw new Exception("You are not authorized to update this application");

            application.Status = model.Status;
            await dbContext.SaveChangesAsync();

            return MapToViewModel(application);
        }
        private static ApplicationViewModel MapToViewModel(Application application)
        {
            return new ApplicationViewModel
            {
                Id = application.Id,
                CandidateId = application.CandidateId,
                JobListingId = application.JobListingId,
                CoverLetter = application.CoverLetter,
                Status = application.Status,
                AppliedAt = application.AppliedAt
            };
        }

    }
}
