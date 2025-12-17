using Microsoft.AspNetCore.Mvc;
using MediatR;
using FIt.Application.Account.DTOs;
using FIt.Application.Account.Commands.LoginUser;
using FIt.Application.Account.Commands.LoginWithGoogle;
using FIt.Application.Account.Commands.RegisterUser;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController(ISender sender) : ControllerBase
    {
        [HttpPost("register")]

        public async Task<ActionResult<AuthResponse>> Register(RegisterUserCommand command)
        {
            return Ok(await sender.Send(command));
        }

        [HttpPost("login")]

        public async Task<ActionResult<AuthResponse>> Login(LoginUserCommand loginUserCommand)
        {
            var userDto = await sender.Send(loginUserCommand);
            return Ok(userDto);
        }

        [HttpPost("google-login")]
        public async Task<ActionResult<AuthResponse>> GoogleLogin([FromBody] LoginWithGoogleCommand command)
        {
            return Ok(await sender.Send(command));
        }
        }
    }  