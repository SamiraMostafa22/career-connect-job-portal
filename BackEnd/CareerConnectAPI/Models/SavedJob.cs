namespace CareerConnectAPI.Models
{
    public class SavedJob
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant? Applicant { get; set; }

        public int JobId { get; set; }
        public Job? Job { get; set; }

        public DateTime SavedAt { get; set; }
    }
}
