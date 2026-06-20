using Job_Board_API.Context;
using Job_Board_API.Models.Dbo;
using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Job_Board_API.Services.Implementations
{
    public class JobListingService : IJobListingService
    {
        private readonly ApplicationDbContext dbContext;

        public JobListingService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<JobListingViewModel>> GetAllAsync()
        {
            return await dbContext.JobListings
                .Where(j => j.Status == "Active")
                .Select(j => MapToViewModel(j))
                .ToListAsync();
        }
        public async Task<JobListingViewModel> GetByIdAsync(Guid id)
        {
            var job = await dbContext.JobListings
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                throw new Exception("Job listing not found");

            return MapToViewModel(job);
        }
        public async Task<JobListingViewModel> CreateAsync(CreateJobListingBinding model, Guid employerId)
        {
            var job = new JobListing
            {
                Id = Guid.NewGuid(),
                EmployerId = employerId,
                Title = model.Title,
                Description = model.Description,
                Location = model.Location,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            dbContext.JobListings.Add(job);
            await dbContext.SaveChangesAsync();

            return MapToViewModel(job);
        }
        public async Task<JobListingViewModel> UpdateAsync(Guid id, CreateJobListingBinding model, Guid employerId)
        {
            var job = await dbContext.JobListings
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                throw new Exception("Job listing is not found");

            if (job.EmployerId != employerId)
                throw new Exception("You are not authorized to edit this listing");

            job.Title = model.Title;
            job.Description = model.Description;
            job.Location = model.Location;

            await dbContext.SaveChangesAsync();

            return MapToViewModel(job);

        }
        public async Task DeleteAsync(Guid id, Guid employerId)
        {
            var job = await dbContext.JobListings.FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                throw new Exception("Job listing is not found");

            if (job.EmployerId != employerId)
                throw new Exception("You are not autorized to delete this listing");

            dbContext.JobListings.Remove(job);
            await dbContext.SaveChangesAsync();
        }
        public async Task<List<JobListingViewModel>> GetMyListingAsync(Guid employerId)
        {
            return await dbContext.JobListings
                .Where(j => j.EmployerId == employerId)
                .Include(j => j.Company)
                .Select(j => MapToViewModel(j))
                .ToListAsync();
        }
        private static JobListingViewModel MapToViewModel(JobListing job)
        {
            return new JobListingViewModel
            {
                Id = job.Id,
                EmployerId = job.EmployerId,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                Status = job.Status,
                CreatedAt = job.CreatedAt,
                Company = job.Company == null ? null : new CompanyViewModel
                {
                    Id = job.Company.Id,
                    Name = job.Company.Name,
                    Website = job.Company.Website
                }
            };
        }
    }

}
