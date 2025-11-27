using Fit.Application.Features.Account.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
namespace Fit.Application.Features.Account.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<AuthResponse>
    {
      
            public string Name { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Password { get; set; }

    }
}
