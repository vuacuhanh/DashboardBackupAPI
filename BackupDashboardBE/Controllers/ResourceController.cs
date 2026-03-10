using BackupDashboardBE.BLL.DTOs.Resource;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class ResourceController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourceController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1,int pageSize = 10)
        {
            var result = await _resourceService.GetPaginatedAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _resourceService.GetByIdAsync(id);
            return Ok(result);
        }

        ////  SysAdmin & CompanyAdmin Thêm/Sửa/Xóa
        //[Authorize(Policy = "CompanyAdmin")]
        //[HttpPost("create")]
        //public async Task<IActionResult> Create([FromBody] POSTResourceDto request)
        //{
        //    var result = await _resourceService.CreateAsync(request);
        //    return Ok(result);
        //}

        [HttpGet("resource-summary/{resourceId}")]
        public async Task<IActionResult> GetResourceSummary(int resourceId, [FromQuery] int days = 30)
        {
            var result = await _resourceService.GetResourceSummaryAsync(resourceId, days);
            return Ok(result);
        }

        //[Authorize(Policy = "CompanyAdmin")]
        //[HttpPut("update/{id}")]
        //public async Task<IActionResult> Update(int id, [FromBody] PUTResourceDto request)
        //{
        //    var result = await _resourceService.UpdateAsync(id, request);
        //    return Ok(result);
        //}

        //[Authorize(Policy = "CompanyAdmin")]
        //[HttpDelete("delete/{id}")]
        //public async Task<IActionResult> ToggleStatus(int id)
        //{
        //    var result = await _resourceService.DeleteSoftAsync(id);
        //    return Ok(result);
        //}
    }
}