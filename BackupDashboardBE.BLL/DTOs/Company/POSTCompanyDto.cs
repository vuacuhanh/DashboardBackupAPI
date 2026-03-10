using System;
using System.Collections.Generic;
using System.Linq;
namespace BackupDashboardBE.BLL.DTOs.Company
{
    public class POSTCompanyDto
    {
        public string CompanyName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public decimal? StorageLimitGb { get; set; }
    }
}
