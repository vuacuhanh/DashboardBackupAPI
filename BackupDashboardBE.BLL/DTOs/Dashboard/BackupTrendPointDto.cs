namespace BackupDashboardBE.BLL.DTOs.Dashboard
{
    public class BackupTrendPointDto
    {
        public string Date { get; set; } = null!;
        public int TotalSuccess { get; set; }
        public int TotalWarning { get; set; }
        public int TotalFailed { get; set; }
        public decimal TotalStoredGb { get; set; }
    }
}
