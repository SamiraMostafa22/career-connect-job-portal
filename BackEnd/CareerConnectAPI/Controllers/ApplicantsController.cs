using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.Applicants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApplicantsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetApplicants()
        {
            var applicants = await _context.Applicants
                .AsNoTracking()
                .Include(a => a.User)
                .Select(a => new
                {
                    a.Id,
                    a.UserId,
                    a.User!.FullName,
                    a.User.Email,
                    a.Phone,
                    a.Location,
                    a.ResumeUrl,
                    a.Bio,
                    a.YearsOfExperience,
                    a.ExpectedSalary
                })
                .OrderBy(a => a.Id)
                .ToListAsync();

            return Ok(applicants);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicant(int id)
        {
            var applicant = await _context.Applicants
                .AsNoTracking()
                .Include(a => a.User)
                .Where(a => a.Id == id)
                .Select(a => new
                {
                    a.Id,
                    a.UserId,
                    a.User!.FullName,
                    a.User.Email,
                    a.Phone,
                    a.Location,
                    a.ResumeUrl,
                    a.Bio,
                    a.YearsOfExperience,
                    a.ExpectedSalary
                })
                .FirstOrDefaultAsync();

            if (applicant == null)
            {
                return NotFound(new { message = "Applicant not found." });
            }

            return Ok(applicant);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApplicant(int id, UpdateApplicantDto dto)
        {
            var applicant = await _context.Applicants
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (applicant == null || applicant.User == null)
            {
                return NotFound(new { message = "Applicant not found." });
            }

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == dto.Email && u.Id != applicant.UserId);

            if (emailExists)
            {
                return BadRequest(new { message = "This email already exists." });
            }

            applicant.User.FullName = dto.FullName;
            applicant.User.Email = dto.Email;
            applicant.Phone = dto.Phone;
            applicant.Location = dto.Location;
            applicant.ResumeUrl = dto.ResumeUrl;
            applicant.Bio = dto.Bio;
            applicant.YearsOfExperience = dto.YearsOfExperience;
            applicant.ExpectedSalary = dto.ExpectedSalary;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
