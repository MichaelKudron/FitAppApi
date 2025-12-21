using Fit.Application.Workouts.Commands.CreateWorkout;
using Fit.Application.Workouts.Commands.ShareWorkoutPlan;
using Fit.Application.Workouts.Commands.AcceptSharedPlan;
using Fit.Application.Workouts.Commands.RejectSharedPlan;
using Fit.Application.Workouts.DTOs;
using Fit.Application.Workouts.Queries.GetWorkouts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class WorkoutController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Create(CreateWorkoutCommand command)
        {
          
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (Guid.TryParse(userIdString, out var userId))
            {
              
                command.UserId = userId;
            }
            else
            {
                return Unauthorized(); 
            }

            await sender.Send(command);
            return Created();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<WorkoutDto>>> GetAll([FromQuery] GetWorkoutsQuery query)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            query.UserId = userId;
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpPost("{workoutId}/share/{friendId}")]
        [Authorize]
        public async Task<ActionResult> Share(int workoutId, Guid friendId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var command = new ShareWorkoutPlanCommand
            {
                WorkoutId = workoutId,
                FriendId = friendId,
                SharerId = userId
            };

            await sender.Send(command);
            return Ok(new { message = "Plan shared successfully" });
        }

        [HttpPost("{workoutId}/accept")]
        [Authorize]
        public async Task<ActionResult> Accept(int workoutId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var command = new AcceptSharedPlanCommand
            {
                WorkoutId = workoutId,
                UserId = userId
            };

            await sender.Send(command);
            return Ok(new { message = "Plan accepted successfully" });
        }

        [HttpPost("{workoutId}/reject")]
        [Authorize]
        public async Task<ActionResult> Reject(int workoutId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var command = new RejectSharedPlanCommand
            {
                WorkoutId = workoutId,
                UserId = userId
            };

            await sender.Send(command);
            return Ok(new { message = "Plan rejected successfully" });
        }
    }
}