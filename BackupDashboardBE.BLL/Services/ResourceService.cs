using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Dashboard;
using BackupDashboardBE.BLL.DTOs.Resource;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Constants;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace BackupDashboardBE.BLL.Services
{
    public class ResourceService : BaseTenantService, IResourceService
    {
        private readonly AppDbContext _db;

        public ResourceService(AppDbContext db, ITenantProvider tenant) : base(tenant)
        {
            _db = db;
        }

        public async Task<BaseResponse<PaginatedList<GETResourceDto>>> GetPaginatedAsync(int pageNumber, int pageSize)
        {
            var query = ApplyTenantFilter(_db.Resources, r => r.CompanyId == Tenant.CompanyId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(r => r.Company)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new GETResourceDto
                {
                    Id = r.Id,
                    CompanyId = r.CompanyId,
                    CompanyName = r.Company.CompanyName,
                    ResourceName = r.ResourceName,
                    ResourceType = r.ResourceType,
                    OsType = r.OsType,
                    CloudPath = r.CloudPath,
                    IsActive = r.IsActive,
                    LastBackupAt = r.LastBackupAt
                })
                .ToListAsync();

            var pagedResult = new PaginatedList<GETResourceDto>(items, totalCount, pageNumber, pageSize);
            return BaseResponse<PaginatedList<GETResourceDto>>.Ok(pagedResult);
        }

        public async Task<BaseResponse<GETResourceDto>> GetByIdAsync(int id)
        {
            var resource = await ApplyTenantFilter(_db.Resources, r => r.CompanyId == Tenant.CompanyId)
                .Include(r => r.Company)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resource == null) return BaseResponse<GETResourceDto>.Fail("Không tìm thấy máy chủ.");

            var dto = new GETResourceDto
            {
                Id = resource.Id,
                CompanyId = resource.CompanyId,
                CompanyName = resource.Company.CompanyName,
                ResourceName = resource.ResourceName,
                ResourceType = resource.ResourceType,
                OsType = resource.OsType,
                CloudPath = resource.CloudPath,
                IsActive = resource.IsActive,
                LastBackupAt = resource.LastBackupAt
            };

            return BaseResponse<GETResourceDto>.Ok(dto);
        }

        public async Task<BaseResponse<DashboardSummaryCardDto>> GetResourceSummaryAsync(int resourceId, int days = 30)
        {
            var query = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId)
                        .Where(b => b.ResourceId == resourceId);

            if (days > 0)
            {
                var fromDate = DateTime.UtcNow.AddDays(-days);
                query = query.Where(b => b.StartAt >= fromDate);
            }

            var stats = await query
                .GroupBy(b => 1)
                .Select(g => new
                {
                    TotalSessions = g.Count(), 
                    TotalSuccess = g.Count(b => b.State == BackupState.Success),
                    TotalWarning = g.Count(b => b.State == BackupState.Warning),
                    TotalFailed = g.Count(b => b.State == BackupState.Failed),
                    TotalProcessed = g.Sum(b => b.ProcessedGb ?? 0),
                    TotalAdded = g.Sum(b => b.AddedGb ?? 0)
                })
                .FirstOrDefaultAsync();

            var result = new DashboardSummaryCardDto
            {
                TotalResources = 1, 
                TotalSessions = stats?.TotalSessions ?? 0, 
                TotalSuccess = stats?.TotalSuccess ?? 0,
                TotalWarning = stats?.TotalWarning ?? 0,
                TotalFailed = stats?.TotalFailed ?? 0,
                TotalProcessedGb = Math.Round(stats?.TotalProcessed ?? 0, 2),
                TotalAddedGb = Math.Round(stats?.TotalAdded ?? 0, 2)
            };

            return BaseResponse<DashboardSummaryCardDto>.Ok(result);
        }

        public async Task<BaseResponse<int>> CreateAsync(POSTResourceDto request)
        {
            int targetCompanyId;

            if (!Tenant.IsSystemAdmin)
            {
                if (request.CompanyId.HasValue && request.CompanyId != Tenant.CompanyId)
                {
                    return BaseResponse<int>.Fail("Thao tác bị từ chối: Bạn không có quyền thêm máy chủ cho công ty khác.");
                }
                targetCompanyId = Tenant.CompanyId ?? 0;
            }
            else
            {
                targetCompanyId = request.CompanyId ?? 0;
                if (targetCompanyId == 0) return BaseResponse<int>.Fail("Vui lòng chỉ định công ty cho máy chủ này.");
            }

            if (targetCompanyId == 0) return BaseResponse<int>.Fail("Dữ liệu công ty không hợp lệ.");

            if (await _db.Resources.AnyAsync(r => r.CompanyId == targetCompanyId && r.ResourceName == request.ResourceName))
            {
                return BaseResponse<int>.Fail("Tên máy chủ này đã tồn tại trong công ty.");
            }

            var newResource = new Resource
            {
                CompanyId = targetCompanyId,
                ResourceName = request.ResourceName,
                ResourceType = request.ResourceType,
                OsType = request.OsType,
                CloudPath = request.CloudPath,
                IsActive = true
            };

            _db.Resources.Add(newResource);
            await _db.SaveChangesAsync();

            return BaseResponse<int>.Ok(newResource.Id, "Thêm mới máy chủ thành công.");
        }

        public async Task<BaseResponse<bool>> UpdateAsync(int id, PUTResourceDto request)
        {
            var resource = await ApplyTenantFilter(_db.Resources, r => r.CompanyId == Tenant.CompanyId)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resource == null) return BaseResponse<bool>.Fail("Không tìm thấy máy chủ.");

            // Kiểm tra trùng tên (nếu đổi tên khác tên hiện tại)
            if (resource.ResourceName != request.ResourceName &&
                await _db.Resources.AnyAsync(r => r.CompanyId == resource.CompanyId && r.ResourceName == request.ResourceName))
            {
                return BaseResponse<bool>.Fail("Tên máy chủ này đã tồn tại trong công ty.");
            }

            resource.ResourceName = request.ResourceName;
            resource.ResourceType = request.ResourceType;
            resource.OsType = request.OsType;
            resource.CloudPath = request.CloudPath;
            resource.IsActive = request.IsActive;

            await _db.SaveChangesAsync();
            return BaseResponse<bool>.Ok(true, "Cập nhật máy chủ thành công.");
        }

        public async Task<BaseResponse<bool>> DeleteSoftAsync(int id)
        {
            var resource = await ApplyTenantFilter(_db.Resources, r => r.CompanyId == Tenant.CompanyId)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resource == null) return BaseResponse<bool>.Fail("Không tìm thấy máy chủ.");

            resource.IsActive = !resource.IsActive; // Xóa mềm
            await _db.SaveChangesAsync();

            string msg = resource.IsActive ? "Đã mở khóa máy chủ." : "Đã khóa máy chủ thành công.";
            return BaseResponse<bool>.Ok(true, msg);
        }
    }
}