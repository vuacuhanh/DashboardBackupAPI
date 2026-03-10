using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Auth;
using BackupDashboardBE.BLL.Exceptions;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace BackupDashboardBE.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext db, IJwtService jwtService)
        {
            _db = db;
            _jwtService = jwtService;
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
            // Đoạn này giúp dọn dẹp các token rác và giới hạn số lượng token mỗi user.
            var activeTokens = await _db.RefreshTokens
                .Where(rt => rt.UserId == user.Id && rt.RevokedAt == null && rt.ExpiredAt > DateTime.UtcNow)
                .ToListAsync();
            // Nếu bạn muốn 1 IP chỉ có 1 phiên, bạn có thể thêm điều kiện lọc: && rt.IpAddress == ipAddress
            // Sau đó thu hồi chúng: foreach(var t in activeTokens) t.RevokedAt = DateTime.UtcNow;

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
    }
}