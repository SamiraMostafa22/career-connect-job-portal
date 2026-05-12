using CareerConnectAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = new
            {
                Users = await _context.Users.CountAsync(),
                Applicants = await _context.Applicants.CountAsync(),
                Companies = await _context.Companies.CountAsync(),
                Jobs = await _context.Jobs.CountAsync(),
                OpenJobs = await _context.Jobs.CountAsync(j => j.Status == "Open"),
                Applications = await _context.JobApplications.CountAsync(),
                SavedJobs = await _context.SavedJobs.CountAsync(),
                Notifications = await _context.Notifications.CountAsync()
            };

            return Ok(stats);
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetCompanyStats(int companyId)
        {
            var jobIds = await _context.Jobs
                .Where(j => j.CompanyId == companyId)
                .Select(j => j.Id)
                .ToListAsync();

            var stats = new
            {
                Jobs = jobIds.Count,
                OpenJobs = await _context.Jobs.CountAsync(j => j.CompanyId == companyId && j.Status == "Open"),
                PausedJobs = await _context.Jobs.CountAsync(j => j.CompanyId == companyId && j.Status == "Paused"),
                ClosedJobs = await _context.Jobs.CountAsync(j => j.CompanyId == companyId && j.Status == "Closed"),
                Applications = await _context.JobApplications.CountAsync(a => jobIds.Contains(a.JobId)),
                Shortlisted = await _context.JobApplications.CountAsync(a => jobIds.Contains(a.JobId) && a.Status == "Shortlisted")
            };

            return Ok(stats);
        }

        [HttpGet("applicant/{applicantId}")]
        public async Task<IActionResult> GetApplicantStats(int applicantId)
        {
            var stats = new
            {
                Applications = await _context.JobApplications.CountAsync(a => a.ApplicantId == applicantId),
                SavedJobs = await _context.SavedJobs.CountAsync(s => s.ApplicantId == applicantId),
                Reviewed = await _context.JobApplications.CountAsync(a => a.ApplicantId == applicantId && a.Status == "Reviewed"),
                Shortlisted = await _context.JobApplications.CountAsync(a => a.ApplicantId == applicantId && a.Status == "Shortlisted"),
                Accepted = await _context.JobApplications.CountAsync(a => a.ApplicantId == applicantId && a.Status == "Accepted")
            };

            return Ok(stats);
        }
    }
}
