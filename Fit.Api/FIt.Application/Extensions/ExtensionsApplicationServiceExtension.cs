using Fit.Application.Interfaces;
using Fit.Application.Services;
using Fit.Infrastructure.Services;
using FIt.Application.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FIt.Application.Extensions
{
    public static class AplicationServiceExtension
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            var assembly = typeof(AplicationServiceExtension).Assembly;

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<IBarcodeReaderService, BarcodeReaderService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<INutritionCalculationService, NutritionCalculationService>();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            services.AddScoped<IBarcodeReaderService, BarcodeReaderService>();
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

            


            return services;
        }
    }
}
