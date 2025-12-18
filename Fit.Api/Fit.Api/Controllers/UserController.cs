using Fit.Application.Users.DTOs;
using Fit.Application.Users.Queries.SearchUsers;
using Fit.Application.Users.Queries.GetUserProfile;
using Fit.Application.Users.Commands.UpdateUser;
using Fit.Application.Users.Commands.DeleteUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ISender _sender;

        public UserController(ISender sender)
        {
            _sender = sender;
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
    }
}
