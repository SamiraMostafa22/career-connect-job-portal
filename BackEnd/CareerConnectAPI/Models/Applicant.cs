namespace CareerConnectAPI.Models
{
    public class Applicant
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public string? Phone { get; set; }

        public string? Location { get; set; }

        public string? ResumeUrl { get; set; }

        public string? Bio { get; set; }

        public int YearsOfExperience { get; set; }

        public decimal? ExpectedSalary { get; set; }

        public List<JobApplication> JobApplications { get; set; } = new();

        public List<SavedJob> SavedJobs { get; set; } = new();

        public List<ApplicantSkill> ApplicantSkills { get; set; } = new();
    }
}
