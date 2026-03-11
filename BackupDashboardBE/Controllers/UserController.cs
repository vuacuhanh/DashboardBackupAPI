using BackupDashboardBE.BLL.DTOs.Auth;
using BackupDashboardBE.BLL.DTOs.User;
using BackupDashboardBE.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackupDashboardBE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUser _userService;

        public UserController(IUser userService)
        {
            _userService = userService;
        }

        [HttpGet("get-all")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> GetAll([FromQuery] int page, int pageSize)
        {
            return Ok(await _userService.GetPaginatedAsync(page, pageSize));
        }

        [HttpGet("getby/{id}")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await _userService.GetMyProfileAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("create")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> Create([FromBody] POSTUserDto request)
        {
            var result = await _userService.CreateAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update/{id}")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] PUTUserDto request)
        {
            var result = await _userService.UpdateAsync(id, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete-soft/{id}")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> DeleteSoft(int id)
        {
            var result = await _userService.DeleteSoftAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete-hard/{id}")]
        [Authorize(Policy = "CompanyAdmin")]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var result = await _userService.DeleteHardAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        
        [HttpPut("my-profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] PUTProfileDto request)
        {
            var result = await _userService.UpdateMyProfileAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}