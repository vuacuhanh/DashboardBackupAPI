namespace BackupDashboardBE.BLL.DTOs.Dashboard
{
    public class DashboardSummaryCardDto
    {
        public int TotalSessions { get; set; }
        public int TotalResources { get; set; }
        public int TotalSuccessfulMachines { get; set; }
        public int TotalSuccess { get; set; }
        public int TotalWarning { get; set; }
        public int TotalFailed { get; set; }
        public decimal TotalProcessedGb { get; set; }
        public decimal TotalAddedGb { get; set; }
        public decimal TotalStoredGb { get; set; }
    }
}
