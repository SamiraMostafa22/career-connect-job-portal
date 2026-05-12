using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Notifications
{
    public class CreateNotificationDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = "";
    }
}
