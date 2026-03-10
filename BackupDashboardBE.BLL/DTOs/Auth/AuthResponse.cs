using BackupDashboardBE.DAL.Enums;
namespace BackupDashboardBE.BLL.DTOs.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime Expiration { get; set; }
        public UserInfoDto User { get; set; } = null!;
    }

    public class UserInfoDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public UserRole Role { get; set; }
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
    }
}
