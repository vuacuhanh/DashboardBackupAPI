using BackupDashboardBE.BLL.Base;
using BackupDashboardBE.BLL.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Interfaces
{
    public interface ICompany
    {
        Task<BaseResponse<PaginatedList<GETCompanyDto>>> GetPaginatedAsync(int pageNumber, int pageSize);
        Task<BaseResponse<GETCompanyDto>> GetByIdAsync(int id);
        Task<BaseResponse<int>> CreateAsync(POSTCompanyDto request);
        Task<BaseResponse<bool>> UpdateAsync(int id, PUTCompanyDto request);
        Task<BaseResponse<bool>> DeleteSoftAsync(int id);
    }
}
