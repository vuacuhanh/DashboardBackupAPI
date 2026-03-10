namespace BackupDashboardBE.BLL.DTOs.Company
{
    public class GETCompanyDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public decimal? StorageLimitGb { get; set; }
        public decimal UsedStorageGb { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
