using FIt.Application.Features.Account.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
namespace FIt.Application.Features.Account.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<AuthResponse>
    {
      
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Password { get; set; }

            public bool Visibility { get; set; }

            public DateTime CreatedAt { get; set; }


    }
}
