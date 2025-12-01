using Fit.Application.Interfaces;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.Persistance;
using Fit.Infrastructure.Repositories;
using Fit.Infrastucture.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fit.Infrastructure.Extensions;
public static class ServiceCollectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        var cs = cfg.GetConnectionString("Default")
                 ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");

        services.AddDbContext<FitDbContext>(o =>
            o.UseSqlServer(cs, sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));
        services.AddScoped<IExcerciseRepository, ExcerciseRepository>();

        // po tym jak FitDbContext implementuje IFitDbContext możesz zrobić po prostu:
        services.AddScoped<IFitDbContext, FitDbContext>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IExerciseSetRepository, ExerciseSetRepository>();

        services.AddScoped<IMuscleGroupRepository, MuscleGroupRepository>();

        services.AddScoped<IWorkoutRepository, WorkoutRepository>();

        return services;
    }

}
