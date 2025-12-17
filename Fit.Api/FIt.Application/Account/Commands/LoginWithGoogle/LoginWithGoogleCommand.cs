using FIt.Application.Account.DTOs;
using MediatR;

namespace FIt.Application.Account.Commands.LoginWithGoogle
{
    public class LoginWithGoogleCommand : IRequest<AuthResponse>
    {
        public string IdToken { get; set; }
    }
}
