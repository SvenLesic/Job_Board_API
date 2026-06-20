using Job_Board_API.Shared.Model.Base;

namespace Job_Board_API.Models.Dbo
{
    public class Company : CompanyBase
    {
        public Guid Id { get; set; }

        public List<User> Users { get; set; }
        public List<JobListing> JobListings { get; set; }
    }
}
