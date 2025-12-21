using Fit.Application.Workouts.Commands.CreateWorkout;
using Fit.Application.Workouts.Commands.ShareWorkoutPlan;
using Fit.Application.Workouts.Commands.AcceptSharedPlan;
using Fit.Application.Workouts.Commands.RejectSharedPlan;
using Fit.Application.Workouts.Commands.UpdateWorkoutSettings;
using Fit.Application.Workouts.Commands.DeleteWorkout;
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
    public class WorkoutController(ISender sender, IWebHostEnvironment env) : ControllerBase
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

            try
            {
                await sender.Send(command);
                return Created();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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

            try
            {
                await sender.Send(command);
                return Ok(new { message = "Plan shared successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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

            try
            {
                await sender.Send(command);
                return Ok(new { message = "Plan accepted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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

            try
            {
                await sender.Send(command);
                return Ok(new { message = "Plan rejected successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/settings")]
        [Authorize]
        public async Task<ActionResult> UpdateSettings(int id, [FromForm] string name, IFormFile? background)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            string? backgroundUrl = null;
            if (background != null && background.Length > 0)
            {
                if (!background.ContentType.StartsWith("image/"))
                    return BadRequest("Only images are allowed.");

                var webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var backgroundsPath = Path.Combine(webRootPath, "workout-backgrounds");
                if (!Directory.Exists(backgroundsPath)) Directory.CreateDirectory(backgroundsPath);

                var extension = Path.GetExtension(background.FileName);
                var fileName = $"workout_{id}_{DateTime.UtcNow.Ticks}{extension}";
                var filePath = Path.Combine(backgroundsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await background.CopyToAsync(stream);
                }

                backgroundUrl = $"/workout-backgrounds/{fileName}";
            }

            var command = new UpdateWorkoutSettingsCommand
            {
                WorkoutId = id,
                UserId = userId,
                Name = name,
                BackgroundImageUrl = backgroundUrl
            };

            try
            {
                var result = await sender.Send(command);
                if (!result) return NotFound();

                return Ok(new { backgroundUrl });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            var result = await sender.Send(new DeleteWorkoutCommand(id, userId));
            if (!result) return NotFound();

            return NoContent();
        }
    }
}