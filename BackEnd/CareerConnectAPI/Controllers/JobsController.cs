using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.Jobs;
using CareerConnectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobDetails>>> GetJobs(
            [FromQuery] string? keyword,
            [FromQuery] string? location,
            [FromQuery] string? jobType,
            [FromQuery] string? workMode,
            [FromQuery] string? status)
        {
            var query = _context.JobDetails.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(j =>
                    j.Title.Contains(keyword) ||
                    j.CompanyName.Contains(keyword) ||
                    j.Description.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(j => j.Location.Contains(location));
            }

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                query = query.Where(j => j.JobType == jobType);
            }

            if (!string.IsNullOrWhiteSpace(workMode))
            {
                query = query.Where(j => j.WorkMode == workMode);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(j => j.Status == status);
            }

            return await query
                .OrderByDescending(j => j.PostedAt)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobDetails>> GetJob(int id)
        {
            var job = await _context.JobDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound(new { message = "Job not found." });
            }

            return job;
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<JobDetails>>> GetJobsByCompany(int companyId)
        {
            return await _context.JobDetails
                .AsNoTracking()
                .Where(j => j.CompanyId == companyId)
                .OrderByDescending(j => j.PostedAt)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Job>> CreateJob(CreateJobDto dto)
        {
            var companyExists = await _context.Companies.AnyAsync(c => c.Id == dto.CompanyId);

            if (!companyExists)
            {
                return BadRequest(new { message = "Company does not exist." });
            }

            if (dto.MinSalary.HasValue && dto.MaxSalary.HasValue && dto.MaxSalary < dto.MinSalary)
            {
                return BadRequest(new { message = "Max salary must be greater than or equal to min salary." });
            }

            var job = new Job
            {
                CompanyId = dto.CompanyId,
                Title = dto.Title,
                Description = dto.Description,
                Responsibilities = dto.Responsibilities,
                Qualifications = dto.Qualifications,
                Benefits = dto.Benefits,
                Location = dto.Location,
                JobType = dto.JobType,
                WorkMode = dto.WorkMode,
                MinSalary = dto.MinSalary,
                MaxSalary = dto.MaxSalary,
                Status = dto.Status,
                Deadline = dto.Deadline
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJob), new { id = job.Id }, job);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(int id, UpdateJobDto dto)
        {
            var job = await _context.Jobs.FindAsync(id);

            if (job == null)
            {
                return NotFound(new { message = "Job not found." });
            }

            var companyExists = await _context.Companies.AnyAsync(c => c.Id == dto.CompanyId);

            if (!companyExists)
            {
                return BadRequest(new { message = "Company does not exist." });
            }

            if (dto.MinSalary.HasValue && dto.MaxSalary.HasValue && dto.MaxSalary < dto.MinSalary)
            {
                return BadRequest(new { message = "Max salary must be greater than or equal to min salary." });
            }

            job.CompanyId = dto.CompanyId;
            job.Title = dto.Title;
            job.Description = dto.Description;
            job.Responsibilities = dto.Responsibilities;
            job.Qualifications = dto.Qualifications;
            job.Benefits = dto.Benefits;
            job.Location = dto.Location;
            job.JobType = dto.JobType;
            job.WorkMode = dto.WorkMode;
            job.MinSalary = dto.MinSalary;
            job.MaxSalary = dto.MaxSalary;
            job.Status = dto.Status;
            job.Deadline = dto.Deadline;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateJobStatus(int id, [FromQuery] string status)
        {
            if (status != "Open" && status != "Paused" && status != "Closed")
            {
                return BadRequest(new { message = "Status must be Open, Paused, or Closed." });
            }

            var job = await _context.Jobs.FindAsync(id);

            if (job == null)
            {
                return NotFound(new { message = "Job not found." });
            }

            job.Status = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);

            if (job == null)
            {
                return NotFound(new { message = "Job not found." });
            }

            var hasApplications = await _context.JobApplications.AnyAsync(a => a.JobId == id);

            if (hasApplications)
            {
                return BadRequest(new { message = "Cannot delete a job that already has applications. Change status to Closed instead." });
            }

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
