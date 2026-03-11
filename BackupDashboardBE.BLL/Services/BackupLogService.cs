using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.BackupLog;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Constants;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using System.Globalization;

namespace BackupDashboardBE.BLL.Services
{
    
    public class BackupLogService : BaseTenantService, IBackupLog
    {
        private readonly AppDbContext _db;
        private readonly ILogParser _parser;

        public BackupLogService(AppDbContext db, ITenantProvider tenant, ILogParser parser) : base(tenant)
        {
            _db = db;
            _parser = parser;
        }

        private async Task CalculateAndUpdateCompanyStorageAsync(int companyId)
        {
            var totalUsedStorage = await _db.BackupLogs
                .Where(b => b.CompanyId == companyId && b.State == BackupState.Success)
                .GroupBy(b => b.ResourceId)
                .Select(group => group
                    .OrderByDescending(log => log.StartAt)
                    .Select(log => log.StoredGb)
                    .FirstOrDefault() ?? 0) 
                .SumAsync(); 

            var company = await _db.Companies.FindAsync(companyId);
            if (company != null)
            {
                company.UsedStorageGb = Math.Round(totalUsedStorage, 3);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<BaseResponse<PaginatedList<GETBackupLogDto>>> GetPaginatedAsync(
            int pageNumber, int pageSize, int? filterCompanyId = null, int? filterResourceId = null, string? state = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            if (!Tenant.IsSystemAdmin && filterCompanyId.HasValue && filterCompanyId.Value != Tenant.CompanyId)
            {
                return BaseResponse<PaginatedList<GETBackupLogDto>>.Fail("Thao tác bị từ chối: Không được phép xem nhật ký của công ty khác.");
            }

            var query = ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId);

            if (Tenant.IsSystemAdmin && filterCompanyId.HasValue)
            {
                query = query.Where(b => b.CompanyId == filterCompanyId.Value);
            }

            if (filterResourceId.HasValue)
            {
                query = query.Where(b => b.ResourceId == filterResourceId.Value);
            }

            if (!string.IsNullOrEmpty(state))
            {
                query = query.Where(b => b.State == state);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(b => b.StartAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                // Cộng thêm 1 ngày để lấy trọn vẹn đến 23:59:59 của ngày toDate
                var endOfDay = toDate.Value.Date.AddDays(1);
                query = query.Where(b => b.StartAt < endOfDay);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(b => b.Company)
                .Include(b => b.Resource)
                .OrderByDescending(b => b.StartAt) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new GETBackupLogDto
                {
                    Id = b.Id,
                    CompanyId = b.CompanyId,
                    CompanyName = b.Company.CompanyName,
                    ResourceId = b.ResourceId,
                    ResourceName = b.Resource.ResourceName,
                    ActionName = b.ActionName,
                    State = b.State,
                    StartAt = b.StartAt,
                    DurationSeconds = b.DurationSeconds,
                    ProcessedGb = b.ProcessedGb,
                    StoredGb = b.StoredGb,
                    ErrorMessage = b.ErrorMessage
                })
                .ToListAsync();

            var pagedResult = new PaginatedList<GETBackupLogDto>(items, totalCount, pageNumber, pageSize);
            return BaseResponse<PaginatedList<GETBackupLogDto>>.Ok(pagedResult);
        }


        public async Task<BaseResponse<BackupLogDetailDto>> GetByIdAsync(int id)
        {
            var log = await ApplyTenantFilter(_db.BackupLogs, b => b.CompanyId == Tenant.CompanyId)
                .Include(b => b.Company)
                .Include(b => b.Resource)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (log == null)
                return BaseResponse<BackupLogDetailDto>.Fail("Không tìm thấy nhật ký hoặc bạn không có quyền xem.");

            var dto = new BackupLogDetailDto
            {
                Id = log.Id,
                CompanyName = log.Company.CompanyName,
                ResourceName = log.Resource.ResourceName,
                ActionName = log.ActionName,
                State = log.State,
                StartAt = log.StartAt,
                FinishAt = log.FinishAt,
                DurationSeconds = log.DurationSeconds,
                ErrorMessage = log.ErrorMessage,
                RawMessage = log.RawMessage,
                ProcessedGb = log.ProcessedGb,
                AddedGb = log.AddedGb,
                StoredGb = log.StoredGb,
                TotalFiles = log.TotalFiles,
                NewFiles = log.NewFiles,
                ChangedFiles = log.ChangedFiles,
                SnapshotId = log.SnapshotId,
                HasParentSnapshot = log.HasParentSnapshot
            };

            return BaseResponse<BackupLogDetailDto>.Ok(dto);
        }


        public async Task<BaseResponse<int>> ImportFileAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".csv" && extension != ".xlsx")
                return BaseResponse<int>.Fail("Chỉ hỗ trợ file .csv và .xlsx");

            var records = new List<LogImportRecord>();

            using (var stream = file.OpenReadStream())
            {
                if (extension == ".csv")
                {
                    var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true };
                    using var reader = new StreamReader(stream);
                    using var csv = new CsvReader(reader, config);
                    records = csv.GetRecords<LogImportRecord>().ToList();
                }
                else // .xlsx
                {
                    records = stream.Query<LogImportRecord>().ToList();
                }
            }

            int importedCount = 0;
            var companies = await _db.Companies.ToDictionaryAsync(c => c.Id);
            var resources = await _db.Resources.ToDictionaryAsync(r => r.ResourceName);

            foreach (var rec in records)
            {
                if (await _db.BackupLogs.AnyAsync(l => l.OriginalLogId == rec.Id)) continue;

                // 1. Xử lý Company (UserId trong file tương ứng với Company)
                if (!companies.TryGetValue(rec.UserId, out var company))
                {
                    company = new Company
                    {
                        CompanyName = rec.UserId == 1 ? "Cấp nước Hà Tĩnh" : (rec.UserId == 2 ? "Bệnh viện Tỉnh" : $"Khách hàng {rec.UserId}"),
                        Email = "unknown@vnpt.vn",
                    };
                    _db.Companies.Add(company);
                    await _db.SaveChangesAsync();
                    companies[rec.UserId] = company;
                }

                // 2. Xử lý ResourceName (Tách tên máy và đường dẫn s3)
                var resParts = rec.ResourceName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var actualResName = resParts[0];
                var cloudPath = resParts.Length > 1 ? resParts[1] : null;

                if (!resources.TryGetValue(actualResName, out var resource))
                {
                    resource = new Resource
                    {
                        CompanyId = company.Id,
                        ResourceName = actualResName,
                        ResourceType = ResourceType.Machine,
                        OsType = OsType.DetectFromMessage(rec.Message),
                        CloudPath = cloudPath
                    };
                    _db.Resources.Add(resource);
                    await _db.SaveChangesAsync();
                    resources[actualResName] = resource;
                }

                // Cập nhật LastBackupAt cho Resource
                resource.LastBackupAt = rec.CreatedAt;

                // 3. Phân tích Log thô
                var parseResult = _parser.Parse(rec.Message);
                var finalState = BackupState.MapFromStateId(rec.StateId);
                if (!string.IsNullOrEmpty(parseResult.SnapshotId))
                {
                    if (!string.IsNullOrEmpty(parseResult.ErrorMessage) || rec.Message.Contains("Warning:"))
                    {
                        finalState = BackupState.Warning;
                    }
                    else
                    {
                        finalState = BackupState.Success;
                    }
                }
                else
                {
                    finalState = BackupState.Failed;

                }
                // 4. Tạo Log
                var log = new BackupLog
                {
                    OriginalLogId = rec.Id,
                    CompanyId = company.Id,
                    ResourceId = resource.Id,
                    ActionName = BackupAction.MapFromActionId(rec.ActionId),
                    State = finalState,
                    CreatedAt = rec.CreatedAt,
                    StartAt = rec.CreatedAt.AddSeconds(-(parseResult.DurationSeconds ?? 0)),
                    FinishAt = rec.CreatedAt,
                    DurationSeconds = parseResult.DurationSeconds,
                    RawMessage = rec.Message,
                    ErrorMessage = parseResult.ErrorMessage,

                    // Metrics phân tích được
                    ProcessedGb = parseResult.ProcessedGb,
                    AddedGb = parseResult.AddedGb,
                    StoredGb = parseResult.StoredGb,
                    TotalFiles = parseResult.TotalFiles,
                    NewFiles = parseResult.NewFiles,
                    ChangedFiles = parseResult.ChangedFiles,
                    SnapshotId = parseResult.SnapshotId,
                    HasParentSnapshot = parseResult.HasParentSnapshot
                };

                _db.BackupLogs.Add(log);
                importedCount++;
            }

            await _db.SaveChangesAsync();
            var affectedCompanyIds = records.Select(r => companies[r.UserId].Id).Distinct().ToList();

            foreach (var dbCompanyId in affectedCompanyIds)
            {
                await CalculateAndUpdateCompanyStorageAsync(dbCompanyId);
            }
            return BaseResponse<int>.Ok(importedCount, $"Import thành công {importedCount} bản ghi.");
        }
    }
}