namespace CareerConnectAPI.Models
{
    public class Job
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string? Responsibilities { get; set; }

        public string? Qualifications { get; set; }

        public string? Benefits { get; set; }

        public string Location { get; set; } = "";

        public string JobType { get; set; } = "";

        public string WorkMode { get; set; } = "";

        public decimal? MinSalary { get; set; }

        public decimal? MaxSalary { get; set; }

        public string Status { get; set; } = "Open";

        public DateTime PostedAt { get; set; }

        public DateTime? Deadline { get; set; }

        public List<JobApplication> JobApplications { get; set; } = new();

        public List<SavedJob> SavedJobs { get; set; } = new();
    }
}
