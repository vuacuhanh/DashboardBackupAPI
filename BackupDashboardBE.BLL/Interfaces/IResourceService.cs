using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Dashboard;
using BackupDashboardBE.BLL.DTOs.Resource;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IResourceService
    {
        Task<BaseResponse<PaginatedList<GETResourceDto>>> GetPaginatedAsync(int pageNumber, int pageSize);
        Task<BaseResponse<DashboardSummaryCardDto>> GetResourceSummaryAsync(int resourceId, int days = 7);
        Task<BaseResponse<GETResourceDto>> GetByIdAsync(int id);
        Task<BaseResponse<int>> CreateAsync(POSTResourceDto request);
        Task<BaseResponse<bool>> UpdateAsync(int id, PUTResourceDto request);
        Task<BaseResponse<bool>> DeleteSoftAsync(int id);
    }
}
