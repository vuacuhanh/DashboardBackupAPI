using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Auth;
using BackupDashboardBE.BLL.DTOs.User;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IUser
    {
        Task<BaseResponse<PaginatedList<GETUserDto>>> GetPaginatedAsync(int pageNumber, int pageSize);
        Task<BaseResponse<GETUserDto>> GetByIdAsync(int id);
        Task<BaseResponse<int>> CreateAsync(POSTUserDto request);
        Task<BaseResponse<bool>> UpdateAsync(int id, PUTUserDto request);
        Task<BaseResponse<bool>> DeleteSoftAsync(int id); 
        Task<BaseResponse<bool>> DeleteHardAsync(int id);

        // api profile
        Task<BaseResponse<GETUserDto>> GetMyProfileAsync();
        Task<BaseResponse<GETUserDto>> UpdateMyProfileAsync(PUTProfileDto request);
    }
}
