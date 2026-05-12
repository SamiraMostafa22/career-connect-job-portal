using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Jobs
{
    public class CreateJobDto
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        public string? Responsibilities { get; set; }

        public string? Qualifications { get; set; }

        public string? Benefits { get; set; }

        [Required]
        [MaxLength(150)]
        public string Location { get; set; } = "";

        [Required]
        [RegularExpression("^(Full Time|Part Time|Internship|Freelance|Contract)$")]
        public string JobType { get; set; } = "Full Time";

        [Required]
        [RegularExpression("^(Onsite|Remote|Hybrid)$")]
        public string WorkMode { get; set; } = "Hybrid";

        [Range(0, 999999999)]
        public decimal? MinSalary { get; set; }

        [Range(0, 999999999)]
        public decimal? MaxSalary { get; set; }

        [RegularExpression("^(Open|Paused|Closed)$")]
        public string Status { get; set; } = "Open";

        public DateTime? Deadline { get; set; }
    }
}
