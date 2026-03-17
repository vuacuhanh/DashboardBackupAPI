using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Dashboard;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IDashboardService
    {
        Task<BaseResponse<DashboardSummaryCardDto>> GetDashboardSummaryCard(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<BaseResponse<List<StorageByResourceDto>>> GetStorageByResourceAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null, int top = 5);
        Task<BaseResponse<List<BackupScatterPointDto>>> GetResourceScatterChartAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<BaseResponse<List<BackupTrendPointDto>>> GetBackupTrendAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<BaseResponse<PaginatedList<LastBackupResourceDto>>> GetLastBackupResourceAsync( int pageNumber, int pageSize,int? companyId = null);
    }
}
