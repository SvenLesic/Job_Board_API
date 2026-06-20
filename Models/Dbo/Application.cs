using Job_Board_API.Shared.Model.Base;

namespace Job_Board_API.Models.Dbo
{
    public class Application : ApplicationBase
    {
        public Guid Id { get; set; }
        public Guid CandidateId { get; set; }
        public Guid JobListingId { get; set; }
        public string Status { get; set; }         
        public DateTime AppliedAt { get; set; }
        public User? Candidate { get; set; }
        public JobListing? JobListing { get; set; }
    }
}
