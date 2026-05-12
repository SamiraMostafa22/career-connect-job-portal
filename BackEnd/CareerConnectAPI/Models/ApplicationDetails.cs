namespace CareerConnectAPI.Models
{
    public class ApplicationDetails
    {
        public int ApplicationId { get; set; }
        public string ApplicationStatus { get; set; } = "";
        public string? CoverLetter { get; set; }
        public string? ResumeUrl { get; set; }
        public DateTime AppliedAt { get; set; }

        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = "";
        public string ApplicantEmail { get; set; } = "";
        public string? Phone { get; set; }
        public string? ApplicantLocation { get; set; }
        public int YearsOfExperience { get; set; }

        public int JobId { get; set; }
        public string JobTitle { get; set; } = "";
        public string JobType { get; set; } = "";
        public string WorkMode { get; set; } = "";

        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = "";
    }
}
