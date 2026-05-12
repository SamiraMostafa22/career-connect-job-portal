using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.SavedJobs
{
    public class CreateSavedJobDto
    {
        [Required]
        public int ApplicantId { get; set; }

        [Required]
        public int JobId { get; set; }
    }
}
