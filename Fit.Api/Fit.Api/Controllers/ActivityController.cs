using Fit.Application.Activity.DTOs;
using Fit.Application.Activity.Queries.GetActivityFeed;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class ActivityController(ISender sender) : ControllerBase
    {
        [HttpGet("feed")]
        public async Task<ActionResult<IEnumerable<ActivityFeedItemDto>>> GetActivityFeed()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var query = new GetActivityFeedQuery { UserId = userId };
            var feed = await sender.Send(query);
            return Ok(feed);
        }
    }
}
