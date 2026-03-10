namespace BackupDashboardBE.BLL.DTOs.BackupLog
{
    public class BackupLogDetailDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = null!;
        public string ResourceName { get; set; } = null!;

        public string ActionName { get; set; } = null!;
        public string State { get; set; } = null!;
        public DateTime? StartAt { get; set; }
        public DateTime? FinishAt { get; set; }
        public int? DurationSeconds { get; set; }

        public string? ErrorMessage { get; set; }
        public string? RawMessage { get; set; }

        public decimal? ProcessedGb { get; set; }
        public decimal? AddedGb { get; set; }
        public decimal? StoredGb { get; set; }
        public int? TotalFiles { get; set; }
        public int? NewFiles { get; set; }
        public int? ChangedFiles { get; set; }
        public string? SnapshotId { get; set; }
        public bool HasParentSnapshot { get; set; }
    }
}
