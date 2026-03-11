using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Auth;
using BackupDashboardBE.BLL.Exceptions;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BackupDashboardBE.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(AppDbContext db, IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _jwtService = jwtService;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetCurrentUserId()
        {
            var userIdStr = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

            int.TryParse(userIdStr, out int userId);
            return userId;
        }

        public async Task<BaseResponse<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress)
        {
            var user = await _db.Users
                .IgnoreQueryFilters()
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new ErrorException(StatusCode.Unauthorized, ErrorCode.InvalidCredential, "Sai tên đăng nhập hoặc mật khẩu.");
            }

            if (!user.IsActive || (user.Company != null && !user.Company.IsActive))
            {
                throw new ErrorException(StatusCode.Forbidden, ErrorCode.UserInactive, "Tài khoản hoặc công ty của bạn đã bị khóa.");
            }

            var authResponse = await GenerateUserTokensAsync(user, ipAddress);
            user.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return BaseResponse<AuthResponse>.Ok(authResponse, "Đăng nhập thành công");
        }

        private static string HashRefreshToken(string token)
        {
            return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }

        public async Task<BaseResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress)
        {
            var tokenHash = HashRefreshToken(request.RefreshToken);
            var existingToken = await _db.RefreshTokens
                .IgnoreQueryFilters()
                .Include(rt => rt.User)
                .ThenInclude(u => u.Company)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

            if (existingToken == null || existingToken.RevokedAt != null || existingToken.ExpiredAt < DateTime.UtcNow)
            {
                throw new ErrorException(StatusCode.Unauthorized, ErrorCode.TokenExpired, "Phiên đăng nhập không hợp lệ hoặc đã hết hạn.");
            }

            var user = existingToken.User;
            if (!user.IsActive || (user.Company != null && !user.Company.IsActive))
            {
                throw new ErrorException(StatusCode.Forbidden, ErrorCode.UserInactive, "Tài khoản hoặc công ty đã bị khóa.");
            }

            existingToken.RevokedAt = DateTime.UtcNow;

            var authResponse = await GenerateUserTokensAsync(user, ipAddress);
            await _db.SaveChangesAsync();

            return BaseResponse<AuthResponse>.Ok(authResponse, "Làm mới token thành công");
        }

        public async Task<BaseResponse<bool>> LogoutAsync(string refreshToken)
        {
            var tokenHash = HashRefreshToken(refreshToken);
            var existingToken = await _db.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

            if (existingToken != null)
            {
                existingToken.RevokedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

            return BaseResponse<bool>.Ok(true, "Đăng xuất thành công.");
        }

        private async Task<AuthResponse> GenerateUserTokensAsync(User user, string? ipAddress)
        {
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshTokenString = _jwtService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = HashRefreshToken(refreshTokenString),
                ExpiredAt = DateTime.UtcNow.AddDays(3),
                IpAddress = ipAddress,
                CreatedAt = DateTime.UtcNow
            };
            _db.RefreshTokens.Add(refreshToken);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenString,
                Expiration = DateTime.UtcNow.AddMinutes(30),
                User = new UserInfoDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Role = user.Role,
                    CompanyId = user.CompanyId,
                    CompanyName = user.Company?.CompanyName
                }
            };
        }

        public async Task<BaseResponse<bool>> ChangeMyPasswordAsync(ChangePasswordDto request)
        {
            int currentUserId = GetCurrentUserId();
            if (currentUserId == 0) return BaseResponse<bool>.Fail("Xác thực thất bại.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null) return BaseResponse<bool>.Fail("Không tìm thấy người dùng.");

            bool isOldPasswordCorrect = BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash);
            if (!isOldPasswordCorrect) return BaseResponse<bool>.Fail("Mật khẩu hiện tại không chính xác.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _db.SaveChangesAsync();

            return BaseResponse<bool>.Ok(true, "Đổi mật khẩu thành công.");
        }
    }
}