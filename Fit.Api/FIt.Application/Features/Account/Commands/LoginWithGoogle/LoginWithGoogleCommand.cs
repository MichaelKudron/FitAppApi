using Fit.Application.Features.Account.DTOs;
using MediatR;

namespace Fit.Application.Features.Account.Commands.LoginWithGoogle
{
    public class LoginWithGoogleCommand : IRequest<AuthResponse>
    {
        public string IdToken { get; set; }
    }
}
