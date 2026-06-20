using Job_Board_API.Context;
using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Job_Board_API.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext dbContext;

        public AdminService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<List<UserViewModel>> GetAllUserAsync()
        {
            return await dbContext.Users.Select(u => new UserViewModel
            {
                Id = u.Id,
                Email = u.Email,
                Role = u.Role,
                CompanyId = u.CompanyId,
                CreatedAt = u.CreatedAt

            }).ToListAsync();
        }
        public async Task DeleteUserAsync(Guid id)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();
        }
        public async Task<List<JobListingViewModel>> GetAllJobListingsAsync()
        {
            return await dbContext.JobListings
                .Include(j => j.Company)
                .Select(j => new JobListingViewModel
                {
                    Id = j.Id,
                    EmployerId = j.EmployerId,
                    Title = j.Title,
                    Description = j.Description,
                    Location = j.Location,
                    Status = j.Status,
                    CreatedAt = j.CreatedAt,
                    Company = j.Company == null ? null : new CompanyViewModel
                    {
                        Id = j.Company.Id,
                        Name = j.Company.Name,
                        Website = j.Company.Website,
                        Description = j.Company.Description
                    }
                })
                .ToListAsync();
        }

        public async Task<JobListingViewModel> UpdateJobStatusAsync(Guid id, string status)
        {
            var job = await dbContext.JobListings
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                throw new Exception("Job listing not found");

            job.Status = status;
            await dbContext.SaveChangesAsync();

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
                    Website = job.Company.Website,
                    Description = job.Company.Description
                }
            };
        }
    }
}
