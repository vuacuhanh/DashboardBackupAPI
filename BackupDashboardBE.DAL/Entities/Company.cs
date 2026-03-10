using BackupDashboardBE.DAL.Common;


namespace BackupDashboardBE.DAL.Entities
{
    public class Company : BaseEntity
    {
        public int Id { get; set; }

        public string CompanyName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public decimal? StorageLimitGb { get; set; }
        public decimal UsedStorageGb { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Resource> Resources { get; set; } = new List<Resource>();
        public ICollection<BackupLog> BackupLogs { get; set; } = new List<BackupLog>();
    }
}
