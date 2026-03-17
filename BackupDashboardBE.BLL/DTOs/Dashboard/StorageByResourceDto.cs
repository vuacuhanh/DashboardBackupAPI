namespace BackupDashboardBE.BLL.DTOs.Dashboard
{
    public class StorageByResourceDto
    {
        public string? ResourceName { get; set; }
        public long TotalProcessedBytes { get; set; }
        public long TotalAddedBytes { get; set; }
        public long TotalStoredBytes { get; set; }
    }
}
