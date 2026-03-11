using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Auth;

namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<BaseResponse<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress);
        Task<BaseResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress);
        Task<BaseResponse<bool>> LogoutAsync(string refreshToken);
        Task<BaseResponse<bool>> ChangeMyPasswordAsync(ChangePasswordDto request);
    }
}
