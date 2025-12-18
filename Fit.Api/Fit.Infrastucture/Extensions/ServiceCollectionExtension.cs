using Fit.Application.Interfaces;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.External.OpenFoodFacts;
using Fit.Infrastructure.Persistance;
using Fit.Infrastructure.Repositories;
using Fit.Infrastructure.Services;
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

        services.AddHttpClient<OpenFoodFactsClient>(client =>
        {
            client.BaseAddress = new Uri("https://world.openfoodfacts.org");
        });

        // po tym jak FitDbContext implementuje IFitDbContext możesz zrobić po prostu:
        services.AddScoped<IFitDbContext, FitDbContext>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IExerciseSetRepository, ExerciseSetRepository>();

        services.AddScoped<IMuscleGroupRepository, MuscleGroupRepository>();

        services.AddScoped<IWorkoutRepository, WorkoutRepository>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductBarcodeService, ProductBarcodeService>();

        services.AddScoped<IMicronutrientDefinitionRepository, MicronutrientDefinitionRepository>();

        services.AddScoped<IUserGoalRepository, UserGoalRepository>();
        services.AddScoped<IUserWeightRepository, UserWeightRepository>();

        return services;
    }

}
