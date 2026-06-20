using Job_Board_API.Shared.Model.Base;

namespace Job_Board_API.Models.Dbo
{
    public class JobListing : JobListingBase
    {
        public Guid Id { get; set; }
        public Guid EmployerId { get; set; }
        public Guid CompanyId { get; set; }
        public string Status { get; set; }         
        public DateTime CreatedAt { get; set; }
        public Company Company { get; set; }
        public User? Employer { get; set; }
        public List<Application> Applications { get; set; }
    }
}
