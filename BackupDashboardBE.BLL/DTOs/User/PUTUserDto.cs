using BackupDashboardBE.DAL.Enums;

namespace BackupDashboardBE.BLL.DTOs.User
{
    public class PUTUserDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public string? NewPassword { get; set; }
    }
}
