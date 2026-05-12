namespace CareerConnectAPI.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job? Job { get; set; }

        public int ApplicantId { get; set; }
        public Applicant? Applicant { get; set; }

        public string? CoverLetter { get; set; }

        public string? ResumeUrl { get; set; }

        public string Status { get; set; } = "Submitted";

        public DateTime AppliedAt { get; set; }
    }
}
