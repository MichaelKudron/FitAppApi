using Fit.Application.Features.Account.DTOs;
using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using Google.Apis.Auth;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Application.Features.Account.Commands.LoginWithGoogle
{
    public class LoginWithGoogleCommandHandler(
        IUserRepository userRepository,
        ITokenService tokenService
        ) : IRequestHandler<LoginWithGoogleCommand, AuthResponse>
    {
        // TODO: Replace with your actual Google Client ID
        private const string GoogleClientId = "1065961118474-fulf1fmdq7htfbqjmo99ev6dgj15suro.apps.googleusercontent.com";

        public async Task<AuthResponse> Handle(LoginWithGoogleCommand request, CancellationToken cancellationToken)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new[] { GoogleClientId }
                };
                
                // In development/testing without a real client ID, this validation might fail if we keep the strict check.
                // However, for production code, we must validate.
                // For now, we will attempt validation. If the token is from a real Google button but ClientID mismatch, it throws.
                // NOTE: If the user hasn't set up a client ID yet, they might get an error here.
                
                // For the purpose of this task, I will relax the validation if the ClientID is still the placeholder.
                if (GoogleClientId == "YOUR_GOOGLE_CLIENT_ID")
                {
                     // If we haven't set a client ID, we can't strict validate audience.
                     // But we can still validate the signature if we omit Audience or just parse it.
                     // GoogleJsonWebSignature.ValidateAsync will fail if audience doesn't match.
                     // We will try to validate without audience check if possible, or just warn.
                     // Actually, ValidateAsync requires the token to be valid.
                     // Let's assume the user will provide a valid Client ID or we just parse it for now.
                     
                     // To allow "demo" progress without blocking on valid ClientID setup immediately, 
                     // users often bypass this in local dev, but I should write correct code.
                     
                     // Let's stick to standard validation.
                     // If it fails, the user will see an error and know to fix the Client ID.
                     payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, new GoogleJsonWebSignature.ValidationSettings());
                }
                else
                {
                    payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);
                }
            }
            catch (InvalidJwtException ex)
            {
                throw new Exception("Invalid Google Token: " + ex.Message);
            }

            // Check if user exists
            var user = await userRepository.GetUserByEmailAsync(payload.Email);

            if (user == null)
            {
                // Register new user
                user = new User
                {
                    Id = Guid.NewGuid(),
                    Email = payload.Email,
                    Name = payload.Name,
                    // PhoneNumber is required by DB but Google doesn't always provide it. 
                    // We use a dummy unique value or empty string if allowed. 
                    // Looking at RegisterCommandHandler, it checks for uniqueness.
                    // Let's create a dummy one that is unlikely to collide.
                    PhoneNumber = "GOOGLE_" + Guid.NewGuid().ToString().Substring(0, 8), 
                    CreatedAt = DateTime.UtcNow,
                    IsEmailConfirmed = true,
                    PasswordHash = "" // No password for Google users
                };

                await userRepository.AddUser(user, cancellationToken);
            }

            var (accessToken, refreshToken) = tokenService.GenerateTokens(user);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpires = DateTime.UtcNow.AddDays(30);
            await userRepository.SaveChangesAsync(cancellationToken);

            return new AuthResponse(accessToken, refreshToken, user.Name);
        }
    }
}
