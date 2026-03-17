
namespace BackupDashboardBE.BLL.DTOs.Dashboard
{
    public class LastBackupResourceDto
    {
        public int Id { get; set; }
        public string ResourceName { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime? LastBackupAt { get; set; }
        public string Status { get; set; } = null!;
    }
}
