using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.BackupLog;
using Microsoft.AspNetCore.Http;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IBackupLog
    {
        Task<BaseResponse<int>> ImportFileAsync(IFormFile file);
        Task<BaseResponse<PaginatedList<GETBackupLogDto>>> GetPaginatedAsync(
            int pageNumber,
            int pageSize,
            int? filterCompanyId = null,
            int? filterResourceId = null,
            string? state = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        Task<BaseResponse<BackupLogDetailDto>> GetByIdAsync(int id);
    }
}
