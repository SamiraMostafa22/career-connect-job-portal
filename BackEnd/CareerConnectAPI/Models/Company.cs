namespace CareerConnectAPI.Models
{
    public class Company
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public string CompanyName { get; set; } = "";

        public string? Industry { get; set; }

        public string? Location { get; set; }

        public string? Website { get; set; }

        public string? LogoUrl { get; set; }

        public string? Description { get; set; }

        public List<Job> Jobs { get; set; } = new();
    }
}
