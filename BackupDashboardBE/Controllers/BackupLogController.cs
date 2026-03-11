using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class BackupLogController : ControllerBase
    {

        private readonly IBackupLog _backupLogService;

        public BackupLogController(IBackupLog backupLog)
        {
            _backupLogService = backupLog;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? companyId = null,
            [FromQuery] int? resourceId = null,
            [FromQuery] string? state = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await _backupLogService.GetPaginatedAsync(page, pageSize, companyId, resourceId, state, fromDate, toDate);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("detail/getby/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _backupLogService.GetByIdAsync(id);
            return Ok(result);
        }


        [HttpPost("upload-log")]
        [Authorize(Policy = "SystemAdminOnly")]
        public async Task<IActionResult> UploadLog(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("Vui lòng chọn file.");
            var result = await _backupLogService.ImportFileAsync(file);
            return Ok(result);
        }
    }
}
