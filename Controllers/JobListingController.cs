using Job_Board_API.Models.Dbo;
using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Job_Board_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobListingsController : ControllerBase
    {
        private readonly IJobListingService _jobListingService;

        public JobListingsController(IJobListingService jobListingService)
        {
            _jobListingService = jobListingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobs = await _jobListingService.GetAllAsync();
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var job = await _jobListingService.GetByIdAsync(id);
                return Ok(job);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create(CreateJobListingBinding model)
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var job = await _jobListingService.CreateAsync(model, employerId);
                return Ok(job);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Update(Guid id, CreateJobListingBinding model)
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var job = await _jobListingService.UpdateAsync(id, model, employerId);
                return Ok(job);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                await _jobListingService.DeleteAsync(id, employerId);
                return Ok("Job listing deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("my")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> GetMyListings()
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var jobs = await _jobListingService.GetMyListingAsync(employerId);
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
