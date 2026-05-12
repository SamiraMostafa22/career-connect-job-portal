using System.ComponentModel.DataAnnotations;

namespace CareerConnectAPI.DTOs.Applications
{
    public class UpdateApplicationStatusDto
    {
        [Required]
        [RegularExpression("^(Submitted|Reviewed|Shortlisted|Rejected|Accepted)$")]
        public string Status { get; set; } = "Submitted";
    }
}
