using Fit.Domain.Repositories;
using FIt.Application.Features.Account.DTOs;
using FIt.Application.Interfaces;
using FIt.Application.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIt.Application.Features.Account.Commands.LoginUser
{
    public class LoginUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService) : IRequestHandler<LoginUserCommand, AuthResponse>
    {

        public async Task<AuthResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUSerByEmailAsync(request.email);
            if (user is null ||
                !passwordHasher.Verify(request.password, user.PasswordHash)) {
                throw new Exception($"invalid email or password");
            }
            var (accessToken, refreshToken) = tokenService.GenerateTokens(user);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpires = DateTime.UtcNow.AddDays(30);

            await userRepository.SaveChangesAsync(cancellationToken);

            return new AuthResponse(accessToken, refreshToken);

        }
    }
}
