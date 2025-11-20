using FIt.Application.Interfaces;
using FIt.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using System.Text;

namespace FIt.Application
{
    public static class AplicationServiceExtension
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            var assembly = typeof(AplicationServiceExtension).Assembly;

            services.AddScoped<ITokenService, TokenService>();

            services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                var tokenKey = configuration["Jwt:Key"] ?? throw new Exception("Token key was not found");
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.AddAuthorization();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));



            services.AddHttpContextAccessor();

            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();


            return services;
        }
    }
}
