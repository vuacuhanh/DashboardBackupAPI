using BackupDashboardBE.DAL.Common;

namespace BackupDashboardBE.DAL.Entities
{
    public class BackupLog : BaseEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }


        public int ResourceId { get; set; }

        public string ActionName { get; set; } = null!;
        public DateTime? StartAt { get; set; }
        public DateTime? FinishAt { get; set; }

        public int? DurationSeconds { get; set; }
        public string State { get; set; } = null!;
        public string? ErrorMessage { get; set; }

        public decimal? ProcessedGb { get; set; } // Tổng dung lượng quét (172.761 GiB)
        public decimal? AddedGb { get; set; }     // Dung lượng tăng thêm (1.490 GiB) 
        public decimal? StoredGb { get; set; }    // Dung lượng thực lưu lên Cloud (1.046 GiB)

        public int? TotalFiles { get; set; }
        public int? NewFiles { get; set; }
        public int? ChangedFiles { get; set; }

        public string? SnapshotId { get; set; }
        public bool HasParentSnapshot { get; set; }
        public string? RawMessage { get; set; }

        public long? OriginalLogId { get; set; }
        public Resource Resource { get; set; } = null!;
        public Company Company { get; set; } = null!;
    }
}
