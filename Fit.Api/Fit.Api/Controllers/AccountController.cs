using FIt.Application.Features.Account.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        [HttpPost("register")]
     
        public async Task<ActionResult<AuthResponse>> Register(RegisterUserCommand command)
        {
            return Ok(await sender.Send(command));
        }

        [HttpPost("login")]
      
        public async Task<ActionResult<AuthResponse>> Login(LoginCommand loginUserQuery)
        {
            var userDto = await sender.Send(loginUserQuery);
            return Ok(userDto);
        }
    }
}
