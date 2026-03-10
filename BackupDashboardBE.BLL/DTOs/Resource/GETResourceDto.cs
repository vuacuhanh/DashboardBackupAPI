namespace BackupDashboardBE.BLL.DTOs.Resource
{
    public class GETResourceDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string ResourceName { get; set; } = null!;
        public string ResourceType { get; set; } = null!;
        public string OsType { get; set; } = null!;
        public string? CloudPath { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastBackupAt { get; set; }
    }
}
