using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.Binding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Job_Board_API.Controllers
{
    [ApiController]
    [Route("appi/[controller]")]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost]
        [Authorize(Roles ="Candidate")]
        public async Task<IActionResult> Create(CreateApplicationBinding model)
        {
            try
            {
                var candidateId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var application = await _applicationService.CreateAsync(model,candidateId);
                return Ok(application);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpGet("my")]
        [Authorize(Roles ="Candidate")]
        public async Task<IActionResult> GetMyApplications()
        {
            try
            {
                var candidateId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var application = await _applicationService.GetMyApplicationsAsync(candidateId);
                return Ok(application);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Withdraw(Guid id)
        {
            try
            {
                var candidateId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                await _applicationService.DeleteAsync(id, candidateId);
                return Ok("Application withdrawn successfully");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpGet("job/{jobId}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> GetByJobId(Guid jobId)
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var application = await _applicationService.GetByJobIdAsync(jobId, employerId);
                return Ok(application);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles ="Employer")]
        public async Task<IActionResult> Update(Guid id, UpdateApplicationStatusBinding model)
        {
            try
            {
                var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var application = await _applicationService.UpdateStatusAsync(id, model, employerId);
                return Ok(application);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


    }
}
