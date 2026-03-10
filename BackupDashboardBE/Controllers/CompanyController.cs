using BackupDashboardBE.BLL.DTOs.Company;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "SystemAdminOnly")] // Chỉ SysAdmin (VNPT) mới được thao tác
    public class CompanyController : ControllerBase
    {
        private readonly ICompany _companyService;

        public CompanyController(ICompany companyService)
        {
            _companyService = companyService;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, int pageSize = 10)
        {
            var result = await _companyService.GetPaginatedAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("getby/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _companyService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] POSTCompanyDto request)
        {
            var result = await _companyService.CreateAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PUTCompanyDto request)
        {
            var result = await _companyService.UpdateAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteSoft(int id)
        {
            var result = await _companyService.DeleteSoftAsync(id);
            return Ok(result);
        }
    }
}