using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Auth;
using BackupDashboardBE.BLL.DTOs.User;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using BackupDashboardBE.DAL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BackupDashboardBE.BLL.Services
{
    public class UserService : BaseTenantService, IUser
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Bổ sung Inject IHttpContextAccessor vào Constructor
        public UserService(AppDbContext db, ITenantProvider tenant, IHttpContextAccessor httpContextAccessor) : base(tenant)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<PaginatedList<GETUserDto>>> GetPaginatedAsync(int pageNumber, int pageSize)
        {
            var query = ApplyTenantFilter(_db.Users, u => u.CompanyId == Tenant.CompanyId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(u => u.Company)
                .OrderByDescending(u => u.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new GETUserDto
                {
                    Id = u.Id,
                    CompanyId = u.CompanyId,
                    CompanyName = u.Company != null ? u.Company.CompanyName : "VNPT System",
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    LastLoginAt = u.LastLoginAt
                })
                .ToListAsync();

            var pagedResult = new PaginatedList<GETUserDto>(items, totalCount, pageNumber, pageSize);
            return BaseResponse<PaginatedList<GETUserDto>>.Ok(pagedResult);
        }

        public async Task<BaseResponse<GETUserDto>> GetByIdAsync(int id)
        {
            // Đơn giản chỉ là tìm trong DB. Hàm ApplyTenantFilter đã chặn Admin công ty này xem trộm người của công ty khác rồi.
            var user = await ApplyTenantFilter(_db.Users, u => u.CompanyId == Tenant.CompanyId)
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return BaseResponse<GETUserDto>.Fail("Không tìm thấy người dùng hoặc bạn không có quyền xem.");

            var userDto = new GETUserDto
            {
                Id = user.Id,
                CompanyId = user.CompanyId,
                CompanyName = user.Company?.CompanyName ?? "VNPT System",
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt
            };

            return BaseResponse<GETUserDto>.Ok(userDto);
        }

        public async Task<BaseResponse<GETUserDto>> GetMyProfileAsync()
        {
            int currentUserId = GetCurrentUserId();
            if (currentUserId == 0) return BaseResponse<GETUserDto>.Fail("Xác thực thất bại. Vui lòng đăng nhập lại.");

            return await GetByIdAsync(currentUserId);
        }

        public async Task<BaseResponse<int>> CreateAsync(POSTUserDto request)
        {
            // Kiểm tra trùng username
            if (await _db.Users.AnyAsync(u => u.Username == request.Username))
                return BaseResponse<int>.Fail("Tên đăng nhập đã tồn tại.");

            var newUser = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FullName = request.FullName,
                Email = request.Email,
                Role = request.Role,
                IsActive = true
            };

            if (!Tenant.IsSystemAdmin)
            {
                if (request.CompanyId.HasValue && request.CompanyId != Tenant.CompanyId)
                {
                    return BaseResponse<int>.Fail("Bạn không có quyền tạo tài khoản cho công ty khác.");
                }

                if (request.Role == UserRole.SystemAdmin)
                {
                    return BaseResponse<int>.Fail("Bạn không có quyền tạo tài khoản Quản trị viên hệ thống.");
                }

                newUser.CompanyId = Tenant.CompanyId;
            }
            else
            {
                newUser.CompanyId = request.CompanyId;
            }

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            return BaseResponse<int>.Ok(newUser.Id, "Tạo mới người dùng thành công.");
        }

        public async Task<BaseResponse<bool>> UpdateAsync(int id, PUTUserDto request)
        {
            // Tìm nhân viên cần sửa (Đã được bảo vệ bởi TenantFilter)
            var user = await ApplyTenantFilter(_db.Users, u => u.CompanyId == Tenant.CompanyId)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return BaseResponse<bool>.Fail("Không tìm thấy người dùng hoặc bạn không có quyền thao tác.");

            if (!Tenant.IsSystemAdmin && request.Role == UserRole.SystemAdmin)
            {
                return BaseResponse<bool>.Fail("Bạn không có quyền cấp quyền Quản trị viên hệ thống.");
            }

            user.FullName = request.FullName;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.Role = request.Role;

            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }

            await _db.SaveChangesAsync();
            return BaseResponse<bool>.Ok(true, "Cập nhật tài khoản thành công.");
        }

        // Xóa mềm
        public async Task<BaseResponse<bool>> DeleteSoftAsync(int id)
        {
            var currentUserIdStr = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

            if (currentUserIdStr != null && int.Parse(currentUserIdStr) == id)
            {
                return BaseResponse<bool>.Fail("Thao tác bị từ chối: Bạn không thể tự khóa tài khoản của chính mình!");
            }

            var user = await ApplyTenantFilter(_db.Users, u => u.CompanyId == Tenant.CompanyId)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return BaseResponse<bool>.Fail("Không tìm thấy người dùng.");

            // Kiểm tra tránh SysAdmin tự khóa tài khoản SysAdmin 
            if (user.Role == UserRole.SystemAdmin && user.IsActive)
            {
                var activeSysAdminsCount = await _db.Users.CountAsync(u => u.Role == UserRole.SystemAdmin && u.IsActive);
                if (activeSysAdminsCount <= 1)
                {
                    return BaseResponse<bool>.Fail("Không thể khóa tài khoản Quản trị viên hệ thống duy nhất còn lại!");
                }
            }

            user.IsActive = !user.IsActive;
            await _db.SaveChangesAsync();

            string msg = user.IsActive ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản thành công.";
            return BaseResponse<bool>.Ok(true, msg);
        }
        // Xóa cứng
        public async Task<BaseResponse<bool>> DeleteHardAsync(int id)
        {
            var currentUserIdStr = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;
            if (currentUserIdStr != null && int.Parse(currentUserIdStr) == id)
            {
                return BaseResponse<bool>.Fail("Thao tác bị từ chối: Bạn không thể tự xóa vĩnh viễn tài khoản của chính mình!");
            }
            var user = await ApplyTenantFilter(_db.Users, u => u.CompanyId == Tenant.CompanyId)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return BaseResponse<bool>.Fail("Không tìm thấy người dùng.");
            if (user.Role == UserRole.SystemAdmin)
            {
                var sysAdminCount = await _db.Users.CountAsync(u => u.Role == UserRole.SystemAdmin);
                if (sysAdminCount <= 1)
                {
                    return BaseResponse<bool>.Fail("Không thể xóa vĩnh viễn tài khoản quản trị viên hệ thống duy nhất này");
                }
            }
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return BaseResponse<bool>.Ok(true, "Đã xóa vĩnh viễn tài khoản người dùng thành công.");

        }


        private int GetCurrentUserId()
        {
            var userIdStr = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

            int.TryParse(userIdStr, out int userId);
            return userId;
        }


        public async Task<BaseResponse<GETUserDto>> UpdateMyProfileAsync(PUTProfileDto request)
        {
            int currentUserId = GetCurrentUserId();
            if (currentUserId == 0) return BaseResponse<GETUserDto>.Fail("Xác thực thất bại.");

            var user = await _db.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == currentUserId);

            if (user == null) return BaseResponse<GETUserDto>.Fail("Không tìm thấy người dùng.");

            user.FullName = request.FullName;
            user.Email = request.Email;
            await _db.SaveChangesAsync();

            // Trả về DTO mới c
            var userDto = new GETUserDto
            {
                Id = user.Id,
                CompanyId = user.CompanyId,
                CompanyName = user.Company?.CompanyName ?? "VNPT System",
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt
            };

            return BaseResponse<GETUserDto>.Ok(userDto, "Cập nhật hồ sơ cá nhân thành công.");
        }

    }
}