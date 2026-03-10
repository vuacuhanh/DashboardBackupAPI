using BackupDashboardBE.DAL.Enums;


namespace BackupDashboardBE.BLL.DTOs.User
{
    public class POSTUserDto
    {
        public int? CompanyId { get; set; } 
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; }
    }
}
