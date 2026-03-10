using BackupDashboardBE.DAL.Enums;

namespace BackupDashboardBE.BLL.Interfaces
{
    public interface ITenantProvider
    {
        int? CompanyId { get; }
        UserRole Role { get; }
        bool IsSystemAdmin { get; }
    }
}
