using CareerConnectAPI.Data;
using CareerConnectAPI.DTOs.Companies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompaniesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies()
        {
            var companies = await _context.Companies
                .AsNoTracking()
                .Include(c => c.User)
                .Select(c => new
                {
                    c.Id,
                    c.UserId,
                    c.User!.FullName,
                    c.User.Email,
                    c.CompanyName,
                    c.Industry,
                    c.Location,
                    c.Website,
                    c.LogoUrl,
                    c.Description
                })
                .OrderBy(c => c.Id)
                .ToListAsync();

            return Ok(companies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompany(int id)
        {
            var company = await _context.Companies
                .AsNoTracking()
                .Include(c => c.User)
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.UserId,
                    c.User!.FullName,
                    c.User.Email,
                    c.CompanyName,
                    c.Industry,
                    c.Location,
                    c.Website,
                    c.LogoUrl,
                    c.Description
                })
                .FirstOrDefaultAsync();

            if (company == null)
            {
                return NotFound(new { message = "Company not found." });
            }

            return Ok(company);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(int id, UpdateCompanyDto dto)
        {
            var company = await _context.Companies
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null || company.User == null)
            {
                return NotFound(new { message = "Company not found." });
            }

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == dto.Email && u.Id != company.UserId);

            if (emailExists)
            {
                return BadRequest(new { message = "This email already exists." });
            }

            company.User.FullName = dto.FullName;
            company.User.Email = dto.Email;
            company.CompanyName = dto.CompanyName;
            company.Industry = dto.Industry;
            company.Location = dto.Location;
            company.Website = dto.Website;
            company.LogoUrl = dto.LogoUrl;
            company.Description = dto.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
