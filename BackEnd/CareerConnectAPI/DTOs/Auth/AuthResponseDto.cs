namespace CareerConnectAPI.DTOs.Auth
{
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public int? ApplicantId { get; set; }
        public int? CompanyId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public string Message { get; set; } = "";
    }
}
