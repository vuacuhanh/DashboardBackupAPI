using BackupDashboardBE.BLL.DTOs.User;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "CompanyAdmin")]
    public class UserController : ControllerBase
    {
        private readonly IUser _userService;

        public UserController(IUser userService)
        {
            _userService = userService;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] int page, int pageSize)
        {
            var result = await _userService.GetPaginatedAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("getby/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] POSTUserDto request)
        {
            var result = await _userService.CreateAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PUTUserDto request)
        {
            var result = await _userService.UpdateAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete-soft/{id}")]
        public async Task<IActionResult> DeleteSoft(int id)
        {
            var result = await _userService.DeleteSoftAsync(id);
            return Ok(result);
        }
        [HttpDelete("delete-hard/{id}")]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var result = await _userService.DeleteHardAsync(id);
            return Ok(result);
        }
    }
}