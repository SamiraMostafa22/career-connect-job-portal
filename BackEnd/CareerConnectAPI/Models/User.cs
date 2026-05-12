using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = "";

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = "";

        [Required]
        [MaxLength(30)]
        public string Role { get; set; } = "";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public Applicant? Applicant { get; set; }

        public Company? Company { get; set; }

        public List<Notification> Notifications { get; set; } = new();
    }
}
