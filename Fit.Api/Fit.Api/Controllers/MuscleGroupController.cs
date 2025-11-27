
using Fit.Application.MuscleGroups.Commands.CreateMuscleGroup;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class MuscleGroupController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult> Create(CreateMuscleGroupCommand command)
        {
            await sender.Send(command);
            return Created();
        }
    }
}
