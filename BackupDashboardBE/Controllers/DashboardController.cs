using BackupDashboardBE.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary-cards")]
        public async Task<IActionResult> GetSummaryCards([FromQuery] int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var result = await _dashboardService.GetDashboardSummaryCard(companyId, startDate, endDate);
            return Ok(result);
        }

        [HttpGet("top-resources-storage")]
        public async Task<IActionResult> GetTopResourcesStorage([FromQuery] int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var result = await _dashboardService.GetStorageByResourceAsync(companyId, startDate, endDate);
            return Ok(result);
        }

        [HttpGet("resources-scatter-chart")]
        public async Task<IActionResult> GetResourceScatterChart([FromQuery] int? companyId = null, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            // Truyền đủ 3 biến xuống Service
            var result = await _dashboardService.GetResourceScatterChartAsync(companyId, startDate, endDate);
            return Ok(result);
        }

        //[HttpGet("backup-trend")]
        //public async Task<IActionResult> GetBackupTrend([FromQuery] int? companyId = null, DateTime? startDate = null, DateTime? endDate = null)
        //{
        //    var result = await _dashboardService.GetBackupTrendAsync(companyId, startDate, endDate);
        //    return Ok(result);
        //}
    }
}