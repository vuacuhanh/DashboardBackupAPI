namespace BackupDashboardBE.BLL.LogParsing
{
    public class ParseResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }

        public decimal? ProcessedGb { get; set; }
        public decimal? AddedGb { get; set; }
        public decimal? StoredGb { get; set; }

        public int? TotalFiles { get; set; }
        public int? NewFiles { get; set; }
        public int? ChangedFiles { get; set; }

        public int? DurationSeconds { get; set; }
        public string? SnapshotId { get; set; }
        public bool HasParentSnapshot { get; set; }
    }
}
