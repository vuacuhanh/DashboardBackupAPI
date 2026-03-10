using BackupDashboardBE.DAL.Common;

namespace BackupDashboardBE.DAL.Entities
{
    public class RefreshToken : BaseEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; } = null!;
        public DateTime ExpiredAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? IpAddress { get; set; }
        public User User { get; set; } = null!;
    }
}
