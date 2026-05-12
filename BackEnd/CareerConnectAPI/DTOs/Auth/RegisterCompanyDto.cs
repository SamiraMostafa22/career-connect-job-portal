using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Auth
{
    public class RegisterCompanyDto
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

        [Required]
        [MaxLength(150)]
        public string CompanyName { get; set; } = "";

        [MaxLength(150)]
        public string? Industry { get; set; }

        [MaxLength(150)]
        public string? Location { get; set; }

        [MaxLength(300)]
        public string? Website { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        public string? Description { get; set; }
    }
}
