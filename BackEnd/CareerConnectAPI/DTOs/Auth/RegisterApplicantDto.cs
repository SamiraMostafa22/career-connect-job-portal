using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Auth
{
    public class RegisterApplicantDto
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = "";

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string? Location { get; set; }

        [MaxLength(500)]
        public string? ResumeUrl { get; set; }

        public string? Bio { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Range(0, 999999999)]
        public decimal? ExpectedSalary { get; set; }
    }
}
