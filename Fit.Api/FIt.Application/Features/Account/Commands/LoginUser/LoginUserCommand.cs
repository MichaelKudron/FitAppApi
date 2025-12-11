using Fit.Application.Features.Account.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.Features.Account.Commands.LoginUser
{
    public class LoginUserCommand : IRequest<AuthResponse>
    {
        public string email {  get; set; } = default!;

        public string password { get; set; } = default!;
    }
}
