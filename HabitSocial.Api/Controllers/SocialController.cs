using HabitSocial.BLL.DTOs;
using HabitSocial.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HabitSocial.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SocialController : ControllerBase
    {
        private readonly ISocialService _socialService;

        public SocialController(ISocialService socialService)
        {
            _socialService = socialService;
        }

        private Guid GetUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdStr, out var userId))
                return userId;
            return Guid.Empty;
        }

        [HttpPost("follow")]
        public async Task<IActionResult> Follow([FromBody] FollowRequest request)
        {
            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var result = await _socialService.FollowUserAsync(userId, request.TargetUserId);
            if (!result)
                return BadRequest(new { message = "Không thể theo dõi người dùng này." });

            return Ok(new { message = "Theo dõi thành công!" });
        }

        [HttpPost("unfollow")]
        public async Task<IActionResult> Unfollow([FromBody] FollowRequest request)
        {
            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var result = await _socialService.UnfollowUserAsync(userId, request.TargetUserId);
            if (!result)
                return BadRequest(new { message = "Không thể bỏ theo dõi người dùng này." });

            return Ok(new { message = "Bỏ theo dõi thành công!" });
        }

        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed()
        {
            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var feed = await _socialService.GetNewsfeedAsync(userId);
            return Ok(feed);
        }
    }
}
