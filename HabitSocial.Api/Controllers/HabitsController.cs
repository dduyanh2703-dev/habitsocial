using HabitSocial.BLL.DTOs;
using HabitSocial.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HabitSocial.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HabitsController : ControllerBase
    {
        private readonly IHabitService _habitService;

        public HabitsController(IHabitService habitService)
        {
            _habitService = habitService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyHabits()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                              ?? User.FindFirst("id")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized(new { message = "Không tìm thấy thông tin người dùng." });
            }

            var habits = await _habitService.GetUserHabitsAsync(userId);
            return Ok(habits);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateHabitRequest request)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                              ?? User.FindFirst("id")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized(new { message = "Không tìm thấy thông tin người dùng." });
            }

            request.UserId = userId;

            var result = await _habitService.CreateHabitAsync(request);
            if (!result)
            {
                return BadRequest(new { message = "Không thể tạo thói quen. Vui lòng kiểm tra lại dữ liệu." });
            }

            return Ok(new { message = "Tạo thói quen thành công!" });
        }

        [HttpPost("{id}/checkin")]
        public async Task<IActionResult> CheckIn(Guid id, [FromQuery] string? note)
        {
            // Note: Nếu [Flatten] không hoạt động trong môi trường của bạn, bạn có thể truyền note qua Query hoặc Body tùy ý.
            var result = await _habitService.CheckInHabitAsync(id, note);
            if (!result)
            {
                return BadRequest(new { message = "Điểm danh thất bại. Thói quen không tồn tại hoặc không ở trạng thái hoạt động." });
            }

            return Ok(new { message = "Điểm danh thói quen thành công!" });
        }
    }
}