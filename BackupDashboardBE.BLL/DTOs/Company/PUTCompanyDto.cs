namespace BackupDashboardBE.BLL.DTOs.Company
{
    public class PUTCompanyDto
    {
        public string CompanyName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public decimal? StorageLimitGb { get; set; }
        public bool IsActive { get; set; }
    }
}
