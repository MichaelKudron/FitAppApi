using Fit.Application.Friendships.Commands.AcceptFriendRequest;
using Fit.Application.Friendships.Commands.RejectFriendRequest;
using Fit.Application.Friendships.Commands.SendFriendRequest;
using Fit.Application.Friendships.DTOs;
using Fit.Application.Friendships.Queries.GetFriends;
using Fit.Application.Friendships.Queries.GetPendingRequests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class FriendshipController(ISender sender) : ControllerBase
    {
        [HttpPost("send")]
        public async Task<ActionResult> SendFriendRequest([FromBody] SendFriendRequestCommand command)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            command.RequesterId = userId;
            await sender.Send(command);
            return Ok(new { message = "Friend request sent" });
        }

        [HttpPost("accept/{friendshipId}")]
        public async Task<ActionResult> AcceptFriendRequest(int friendshipId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var command = new AcceptFriendRequestCommand
            {
                FriendshipId = friendshipId,
                UserId = userId
            };

            await sender.Send(command);
            return Ok(new { message = "Friend request accepted" });
        }

        [HttpPost("reject/{friendshipId}")]
        public async Task<ActionResult> RejectFriendRequest(int friendshipId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var command = new RejectFriendRequestCommand
            {
                FriendshipId = friendshipId,
                UserId = userId
            };

            await sender.Send(command);
            return Ok(new { message = "Friend request rejected" });
        }

        [HttpGet("friends")]
        public async Task<ActionResult<IEnumerable<FriendDto>>> GetFriends()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var query = new GetFriendsQuery { UserId = userId };
            var friends = await sender.Send(query);
            return Ok(friends);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<PendingRequestDto>>> GetPendingRequests()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var query = new GetPendingRequestsQuery { UserId = userId };
            var requests = await sender.Send(query);
            return Ok(requests);
        }
    }
}
