using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.Auth;
using CareerConnectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Applicant)
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.PasswordHash == dto.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            if (!user.IsActive)
            {
                return BadRequest(new { message = "This account is deactivated." });
            }

            return new AuthResponseDto
            {
                UserId = user.Id,
                ApplicantId = user.Applicant?.Id,
                CompanyId = user.Company?.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Message = "Login successful."
            };
        }

        [HttpPost("register-applicant")]
        public async Task<ActionResult<AuthResponseDto>> RegisterApplicant(RegisterApplicantDto dto)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);

            if (emailExists)
            {
                return BadRequest(new { message = "This email already exists." });
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password,
                Role = "Applicant"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var applicant = new Applicant
            {
                UserId = user.Id,
                Phone = dto.Phone,
                Location = dto.Location,
                ResumeUrl = dto.ResumeUrl,
                Bio = dto.Bio,
                YearsOfExperience = dto.YearsOfExperience,
                ExpectedSalary = dto.ExpectedSalary
            };

            _context.Applicants.Add(applicant);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                ApplicantId = applicant.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Message = "Applicant registered successfully."
            };
        }

        [HttpPost("register-company")]
        public async Task<ActionResult<AuthResponseDto>> RegisterCompany(RegisterCompanyDto dto)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);

            if (emailExists)
            {
                return BadRequest(new { message = "This email already exists." });
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password,
                Role = "Company"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var company = new Company
            {
                UserId = user.Id,
                CompanyName = dto.CompanyName,
                Industry = dto.Industry,
                Location = dto.Location,
                Website = dto.Website,
                LogoUrl = dto.LogoUrl,
                Description = dto.Description
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                CompanyId = company.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Message = "Company registered successfully."
            };
        }
    }
}
