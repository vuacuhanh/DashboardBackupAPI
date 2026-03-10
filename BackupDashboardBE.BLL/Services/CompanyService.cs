using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Company;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Services
{
    public class CompanyService : BaseTenantService, ICompany
    {
        private readonly AppDbContext _db;

        public CompanyService(AppDbContext db, ITenantProvider tenant) : base(tenant)
        {
            _db = db;
        }

        public async Task<BaseResponse<PaginatedList<GETCompanyDto>>> GetPaginatedAsync(int pageNumber, int pageSize)
        {
            var query = ApplyTenantFilter(_db.Companies, c => c.Id == Tenant.CompanyId);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new GETCompanyDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    StorageLimitGb = c.StorageLimitGb,
                    UsedStorageGb = c.UsedStorageGb,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            var pagedResult = new PaginatedList<GETCompanyDto>(items, totalCount, pageNumber, pageSize);
            return BaseResponse<PaginatedList<GETCompanyDto>>.Ok(pagedResult);
        }

        public async Task<BaseResponse<GETCompanyDto>> GetByIdAsync(int id)
        {
            var company = await ApplyTenantFilter(_db.Companies, c => c.Id == Tenant.CompanyId)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null) return BaseResponse<GETCompanyDto>.Fail("Không tìm thấy thông tin công ty hoặc bạn không có quyền truy cập.");

            var companyDto = new GETCompanyDto
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                Email = company.Email,
                Phone = company.Phone,
                StorageLimitGb = company.StorageLimitGb,
                UsedStorageGb = company.UsedStorageGb,
                IsActive = company.IsActive,
                CreatedAt = company.CreatedAt
            };

            return BaseResponse<GETCompanyDto>.Ok(companyDto);
        }

        public async Task<BaseResponse<int>> CreateAsync(POSTCompanyDto request)
        {
            if (!Tenant.IsSystemAdmin)
            {
                return BaseResponse<int>.Fail("Chỉ Quản trị viên hệ thống mới có quyền tạo công ty mới.");
            }

            if (await _db.Companies.AnyAsync(c => c.CompanyName == request.CompanyName))
            {
                return BaseResponse<int>.Fail("Tên công ty đã tồn tại trong hệ thống.");
            }

            var newCompany = new Company
            {
                CompanyName = request.CompanyName,
                Email = request.Email,
                Phone = request.Phone,
                StorageLimitGb = request.StorageLimitGb,
                IsActive = true
            };

            _db.Companies.Add(newCompany);
            await _db.SaveChangesAsync();

            return BaseResponse<int>.Ok(newCompany.Id, "Thêm mới công ty thành công.");
        }

        public async Task<BaseResponse<bool>> UpdateAsync(int id, PUTCompanyDto request)
        {

            var company = await ApplyTenantFilter(_db.Companies, c => c.Id == Tenant.CompanyId)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null) return BaseResponse<bool>.Fail("Không tìm thấy thông tin công ty.");

            if (company.CompanyName != request.CompanyName && await _db.Companies.AnyAsync(c => c.CompanyName == request.CompanyName))
            {
                return BaseResponse<bool>.Fail("Tên công ty này đã được sử dụng bởi một đơn vị khác.");
            }

            company.CompanyName = request.CompanyName;
            company.Email = request.Email;
            company.Phone = request.Phone;

            if (Tenant.IsSystemAdmin)
            {
                company.StorageLimitGb = request.StorageLimitGb;
                company.IsActive = request.IsActive;
            }

            await _db.SaveChangesAsync();
            return BaseResponse<bool>.Ok(true, "Cập nhật thông tin công ty thành công.");
        }

        public async Task<BaseResponse<bool>> DeleteSoftAsync(int id)
        {
            if (!Tenant.IsSystemAdmin)
            {
                return BaseResponse<bool>.Fail("Chỉ Quản trị viên hệ thống mới có quyền khóa/mở khóa công ty.");
            }

            if (Tenant.CompanyId == id)
            {
                return BaseResponse<bool>.Fail("Thao tác bị từ chối: Bạn không thể khóa tổ chức chủ quản của chính mình!");
            }

            var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == id);

            if (company == null) return BaseResponse<bool>.Fail("Không tìm thấy thông tin công ty.");

            company.IsActive = !company.IsActive;
            await _db.SaveChangesAsync();

            string msg = company.IsActive ? "Đã mở khóa công ty." : "Đã khóa công ty thành công. Các user thuộc công ty này sẽ không thể đăng nhập.";
            return BaseResponse<bool>.Ok(true, msg);
        }
    }
}