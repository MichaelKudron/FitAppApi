using Fit.Application.Users.DTOs;
using Fit.Application.Users.Queries.SearchUsers;
using Fit.Application.Users.Queries.GetUserProfile;
using Fit.Application.Users.Commands.UpdateUser;
using Fit.Application.Users.Commands.DeleteUser;
using Fit.Application.Users.Commands.UpdateUserAvatar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IO;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IWebHostEnvironment _env;

        public UserController(ISender sender, IWebHostEnvironment env)
        {
            _sender = sender;
            _env = env;
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserSearchResultDto>>> SearchUsers([FromQuery] string term)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var query = new SearchUsersQuery 
            { 
                SearchTerm = term,
                CurrentUserId = userId
            };

            var results = await _sender.Send(query);
            return Ok(results);
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserProfileDto>> GetProfile()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var query = new GetUserProfileQuery(userId);
            var result = await _sender.Send(query);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPut("me")]
        public async Task<ActionResult> UpdateProfile([FromBody] UpdateUserCommand command)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            command.UserId = userId;
            var result = await _sender.Send(command);

            if (!result) return NotFound();

            return NoContent();
        }

        [HttpDelete("me")]
        public async Task<ActionResult> DeleteAccount()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var result = await _sender.Send(new DeleteUserCommand(userId));

            if (!result) return NotFound();
            
            return NoContent();
        }
        [HttpPost("avatar")]
        public async Task<ActionResult<string>> UploadAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            if (!file.ContentType.StartsWith("image/"))
                return BadRequest("Only images are allowed.");

            var webRootPath = _env.WebRootPath;
            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var avatarsPath = Path.Combine(webRootPath, "avatars");
            if (!Directory.Exists(avatarsPath))
                Directory.CreateDirectory(avatarsPath);

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{userId}_{DateTime.UtcNow.Ticks}{extension}";
            var filePath = Path.Combine(avatarsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var avatarUrl = $"/avatars/{fileName}";

            var result = await _sender.Send(new UpdateUserAvatarCommand 
            { 
                UserId = userId, 
                AvatarUrl = avatarUrl 
            });

            if (!result) return NotFound();

            return Ok(new { url = avatarUrl });
        }
    }
}
