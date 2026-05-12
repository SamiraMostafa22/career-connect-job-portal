using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Applications
{
    public class CreateApplicationDto
    {
        [Required]
        public int JobId { get; set; }

        [Required]
        public int ApplicantId { get; set; }

        [MaxLength(2000)]
        public string? CoverLetter { get; set; }

        [MaxLength(500)]
        public string? ResumeUrl { get; set; }
    }
}
