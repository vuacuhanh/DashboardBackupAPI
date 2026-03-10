using BackupDashboardBE.DAL.Common;
using BackupDashboardBE.DAL.Enums;

namespace BackupDashboardBE.DAL.Entities
{
    public class User : BaseEntity
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }

        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        // Enum Role
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }
        // Navigation Properties
        public Company? Company { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
