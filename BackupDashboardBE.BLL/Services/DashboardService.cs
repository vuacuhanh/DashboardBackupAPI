using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Dashboard;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Constants;
using BackupDashboardBE.DAL.Data;
using Microsoft.EntityFrameworkCore;


namespace BackupDashboardBE.BLL.Services
{
    public class DashboardService : BaseTenantService, IDashboardService
    {
        private readonly AppDbContext _db;

        public DashboardService(AppDbContext db, ITenantProvider tenant) : base(tenant)
        {
            _db = db;
        }

        public async Task<BaseResponse<DashboardSummaryCardDto>> GetDashboardSummaryCard(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (!Tenant.IsSystemAdmin && companyId.HasValue && companyId.Value != Tenant.CompanyId)
                return BaseResponse<DashboardSummaryCardDto>.Fail("Thao tác bị từ chối.");

            var resourceQuery = ApplyTenantFilter(_db.Resources, r => r.CompanyId == Tenant.CompanyId).Where(r => r.IsActive);
            var logQuery = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId);

            if (Tenant.IsSystemAdmin && companyId.HasValue)
            {
                resourceQuery = resourceQuery.Where(r => r.CompanyId == companyId.Value);
                logQuery = logQuery.Where(b => b.CompanyId == companyId.Value);
            }

            if (startDate.HasValue) logQuery = logQuery.Where(b => b.StartAt >= startDate.Value);
            if (endDate.HasValue) logQuery = logQuery.Where(b => b.StartAt < endDate.Value.Date.AddDays(1));

            int totalResources = await resourceQuery.CountAsync();
            int successfulMachinesCount = await logQuery.Where(b => b.State == BackupState.Success).Select(b => b.ResourceId).Distinct().CountAsync();

            var logStats = await logQuery
                .GroupBy(b => 1)
                .Select(g => new
                {
                    TotalSessions = g.Count(),
                    TotalSuccess = g.Count(b => b.State == BackupState.Success),
                    TotalWarning = g.Count(b => b.State == BackupState.Warning),
                    TotalFailed = g.Count(b => b.State == BackupState.Failed),
                    TotalProcessed = g.Sum(b => b.ProcessedGb ?? 0),
                    TotalAdded = g.Sum(b => b.AddedGb ?? 0),
                    TotalStored = g.Sum(b => b.StoredGb ?? 0)
                })
                .FirstOrDefaultAsync();

            var result = new DashboardSummaryCardDto
            {
                TotalResources = totalResources,
                TotalSuccessfulMachines = successfulMachinesCount,
                TotalSessions = logStats?.TotalSessions ?? 0,
                TotalSuccess = logStats?.TotalSuccess ?? 0,
                TotalWarning = logStats?.TotalWarning ?? 0,
                TotalFailed = logStats?.TotalFailed ?? 0,
                TotalProcessedGb = Math.Round(logStats?.TotalProcessed ?? 0, 2),
                TotalAddedGb = Math.Round(logStats?.TotalAdded ?? 0, 2),
                TotalStoredGb = Math.Round(logStats?.TotalStored ?? 0, 2)
            };

            return BaseResponse<DashboardSummaryCardDto>.Ok(result);
        }

        // Biểu đồ top máy sử dụng nhiều dung lượng nhất (theo Resource)
        public async Task<BaseResponse<List<StorageByResourceDto>>> GetStorageByResourceAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null, int top = 5)
        {
            if (!Tenant.IsSystemAdmin && companyId.HasValue && companyId.Value != Tenant.CompanyId)
                return BaseResponse<List<StorageByResourceDto>>.Fail("Thao tác bị từ chối.");

            var query = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId);
            if (Tenant.IsSystemAdmin && companyId.HasValue) query = query.Where(b => b.CompanyId == companyId.Value);

            // Lọc ngày
            if (startDate.HasValue) query = query.Where(b => b.StartAt >= startDate.Value);
            if (endDate.HasValue) query = query.Where(b => b.StartAt < endDate.Value.Date.AddDays(1));

            const decimal GbToBytes = 1073741824m;

            var result = await query
                .Include(b => b.Resource)
                .GroupBy(b => b.Resource.ResourceName)
                .Select(g => new StorageByResourceDto
                {
                    ResourceName = g.Key,
                    TotalProcessedBytes = (long)(g.Sum(x => x.ProcessedGb ?? 0) * GbToBytes),
                    TotalAddedBytes = (long)(g.Sum(x => x.AddedGb ?? 0) * GbToBytes)
                })
                .OrderByDescending(x => x.TotalProcessedBytes)
                .Take(top)
                .ToListAsync();

            return BaseResponse<List<StorageByResourceDto>>.Ok(result);
        }

        public async Task<BaseResponse<List<BackupScatterPointDto>>> GetResourceScatterChartAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId);

            // Bổ sung dòng này để SysAdmin có thể lọc theo công ty
            if (Tenant.IsSystemAdmin && companyId.HasValue)
                query = query.Where(b => b.CompanyId == companyId.Value);

            var start = startDate ?? DateTime.UtcNow.AddDays(-7).Date;
            var end = endDate.HasValue ? endDate.Value.Date.AddDays(1) : DateTime.UtcNow.AddDays(1).Date;
            query = query.Where(b => b.StartAt >= start && b.StartAt < end);

            var result = await query
                .Include(b => b.Resource)
                .Where(b => b.StartAt.HasValue && b.DurationSeconds.HasValue)
                .Select(b => new BackupScatterPointDto
                {
                    ResourceName = b.Resource.ResourceName,
                    StartAt = b.StartAt!.Value,
                    DurationSeconds = b.DurationSeconds!.Value,
                    State = b.State,
                    ProcessedGb = Math.Round(b.ProcessedGb ?? 0, 2)
                })
                .OrderBy(x => x.StartAt)
                .ToListAsync();

            return BaseResponse<List<BackupScatterPointDto>>.Ok(result);
        }

        // 4. BIỂU ĐỒ TREND (XU HƯỚNG BACKUP THEO NGÀY)
        public async Task<BaseResponse<List<BackupTrendPointDto>>> GetBackupTrendAsync(int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (!Tenant.IsSystemAdmin && companyId.HasValue && companyId.Value != Tenant.CompanyId)
                return BaseResponse<List<BackupTrendPointDto>>.Fail("Thao tác bị từ chối.");

            var query = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId);
            if (Tenant.IsSystemAdmin && companyId.HasValue) query = query.Where(b => b.CompanyId == companyId.Value);

            var start = startDate ?? DateTime.UtcNow.AddDays(-7).Date;
            var end = endDate.HasValue ? endDate.Value.Date.AddDays(1) : DateTime.UtcNow.AddDays(1).Date;
            query = query.Where(b => b.StartAt >= start && b.StartAt < end);

            var trendData = await query
                .Where(b => b.StartAt.HasValue)
                .GroupBy(b => b.StartAt!.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Success = g.Count(b => b.State == BackupState.Success),
                    Warning = g.Count(b => b.State == BackupState.Warning),
                    Failed = g.Count(b => b.State == BackupState.Failed),
                    StoredGb = g.Sum(b => b.StoredGb ?? 0)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var result = trendData.Select(x => new BackupTrendPointDto
            {
                Date = x.Date.ToString("dd/MM/yyyy"),
                TotalSuccess = x.Success,
                TotalWarning = x.Warning,
                TotalFailed = x.Failed,
                TotalStoredGb = Math.Round(x.StoredGb, 2)
            }).ToList();

            return BaseResponse<List<BackupTrendPointDto>>.Ok(result);
        }
    }
}