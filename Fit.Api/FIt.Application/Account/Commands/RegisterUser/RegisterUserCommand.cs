using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using FIt.Application.Account.DTOs;
namespace FIt.Application.Account.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<AuthResponse>
    {
      
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public int Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }

    }
}
