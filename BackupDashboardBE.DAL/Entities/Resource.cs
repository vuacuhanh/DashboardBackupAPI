using BackupDashboardBE.DAL.Common;

namespace BackupDashboardBE.DAL.Entities
{
    public class Resource : BaseEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        
        public string ResourceName { get; set; } = null!;

        public string ResourceType { get; set; } = null!; 
        public string OsType { get; set; } = null!;    
        public string? CloudPath { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastBackupAt { get; set; }
        // Navigation Properties
        public Company Company { get; set; } = null!;
        public ICollection<BackupLog> BackupLogs { get; set; } = new List<BackupLog>();
    }
}
