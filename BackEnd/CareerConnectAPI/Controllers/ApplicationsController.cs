using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.Applications;
using CareerConnectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApplicationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationDetails>>> GetApplications()
        {
            return await _context.ApplicationDetails
                .AsNoTracking()
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        [HttpGet("applicant/{applicantId}")]
        public async Task<ActionResult<IEnumerable<ApplicationDetails>>> GetApplicationsByApplicant(int applicantId)
        {
            return await _context.ApplicationDetails
                .AsNoTracking()
                .Where(a => a.ApplicantId == applicantId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<ApplicationDetails>>> GetApplicationsByCompany(int companyId)
        {
            return await _context.ApplicationDetails
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<JobApplication>> Apply(CreateApplicationDto dto)
        {
            var job = await _context.Jobs.FindAsync(dto.JobId);

            if (job == null)
            {
                return BadRequest(new { message = "Job does not exist." });
            }

            if (job.Status != "Open")
            {
                return BadRequest(new { message = "This job is not open for applications." });
            }

            var applicantExists = await _context.Applicants.AnyAsync(a => a.Id == dto.ApplicantId);

            if (!applicantExists)
            {
                return BadRequest(new { message = "Applicant does not exist." });
            }

            var duplicate = await _context.JobApplications
                .AnyAsync(a => a.JobId == dto.JobId && a.ApplicantId == dto.ApplicantId);

            if (duplicate)
            {
                return BadRequest(new { message = "You already applied for this job." });
            }

            var application = new JobApplication
            {
                JobId = dto.JobId,
                ApplicantId = dto.ApplicantId,
                CoverLetter = dto.CoverLetter,
                ResumeUrl = dto.ResumeUrl,
                Status = "Submitted"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return application;
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateApplicationStatus(int id, UpdateApplicationStatusDto dto)
        {
            var application = await _context.JobApplications.FindAsync(id);

            if (application == null)
            {
                return NotFound(new { message = "Application not found." });
            }

            application.Status = dto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var application = await _context.JobApplications.FindAsync(id);

            if (application == null)
            {
                return NotFound(new { message = "Application not found." });
            }

            _context.JobApplications.Remove(application);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
