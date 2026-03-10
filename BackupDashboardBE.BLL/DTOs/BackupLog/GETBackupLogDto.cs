namespace BackupDashboardBE.BLL.DTOs.BackupLog
{
    public class GETBackupLogDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int ResourceId { get; set; }
        public string? ResourceName { get; set; }

        public string ActionName { get; set; } = null!;
        public string State { get; set; } = null!;
        public DateTime? StartAt { get; set; }
        public int? DurationSeconds { get; set; }

        public decimal? ProcessedGb { get; set; }
        public decimal? StoredGb { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
