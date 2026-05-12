using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.SavedJobs;
using CareerConnectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SavedJobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SavedJobsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("applicant/{applicantId}")]
        public async Task<ActionResult<IEnumerable<JobDetails>>> GetSavedJobsByApplicant(int applicantId)
        {
            var jobIds = await _context.SavedJobs
                .AsNoTracking()
                .Where(s => s.ApplicantId == applicantId)
                .Select(s => s.JobId)
                .ToListAsync();

            return await _context.JobDetails
                .AsNoTracking()
                .Where(j => jobIds.Contains(j.JobId))
                .OrderByDescending(j => j.PostedAt)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<SavedJob>> SaveJob(CreateSavedJobDto dto)
        {
            var applicantExists = await _context.Applicants.AnyAsync(a => a.Id == dto.ApplicantId);
            var jobExists = await _context.Jobs.AnyAsync(j => j.Id == dto.JobId);

            if (!applicantExists)
            {
                return BadRequest(new { message = "Applicant does not exist." });
            }

            if (!jobExists)
            {
                return BadRequest(new { message = "Job does not exist." });
            }

            var duplicate = await _context.SavedJobs
                .AnyAsync(s => s.ApplicantId == dto.ApplicantId && s.JobId == dto.JobId);

            if (duplicate)
            {
                return BadRequest(new { message = "This job is already saved." });
            }

            var savedJob = new SavedJob
            {
                ApplicantId = dto.ApplicantId,
                JobId = dto.JobId
            };

            _context.SavedJobs.Add(savedJob);
            await _context.SaveChangesAsync();

            return savedJob;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSavedJob(int id)
        {
            var savedJob = await _context.SavedJobs.FindAsync(id);

            if (savedJob == null)
            {
                return NotFound(new { message = "Saved job not found." });
            }

            _context.SavedJobs.Remove(savedJob);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("applicant/{applicantId}/job/{jobId}")]
        public async Task<IActionResult> DeleteSavedJobByApplicantAndJob(int applicantId, int jobId)
        {
            var savedJob = await _context.SavedJobs
                .FirstOrDefaultAsync(s => s.ApplicantId == applicantId && s.JobId == jobId);

            if (savedJob == null)
            {
                return NotFound(new { message = "Saved job not found." });
            }

            _context.SavedJobs.Remove(savedJob);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
