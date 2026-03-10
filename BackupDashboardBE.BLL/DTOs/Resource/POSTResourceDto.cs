using System.ComponentModel.DataAnnotations;
namespace BackupDashboardBE.BLL.DTOs.Resource
{
    public class POSTResourceDto
    {
        public int? CompanyId { get; set; } 

        [Required]
        public string ResourceName { get; set; } = null!;
        [Required]
        public string ResourceType { get; set; } = null!;
        [Required]
        public string OsType { get; set; } = null!;
        public string? CloudPath { get; set; }
    }
}
