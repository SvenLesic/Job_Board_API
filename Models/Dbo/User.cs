using Job_Board_API.Shared.Model.Base;

namespace Job_Board_API.Models.Dbo
{
    public class User : UserBase
    {
        public Guid Id { get; set; }
        public string PasswordHash { get; set; }
        public Guid? CompanyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public Company? Company { get; set; }           
        public List<JobListing> JobListings { get; set; }
        public List<Application> Applications { get; set; }
    }
}
