using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;

namespace Fit.Application.Meals.Commands.CreateMeal;

public class CreateMealCommandHandler : IRequestHandler<CreateMealCommand, Guid>
{
    private readonly IFitDbContext _dbContext;
    private readonly IUserContext _userContext;

    public CreateMealCommandHandler(IFitDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task<Guid> Handle(CreateMealCommand request, CancellationToken cancellationToken)
    {
        var currentUser = _userContext.GetCurrentUser();
        if (currentUser == null)
            throw new UnauthorizedAccessException("User not authenticated");

        var meal = new Meal
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            UserId = currentUser.Id,
            IsPublic = request.IsPublic,
            ServingsCount = request.ServingsCount,
            CreatedAt = DateTime.UtcNow
        };

        // Dodaj składniki
        foreach (var ingredientDto in request.Ingredients)
        {
            var ingredient = new MealIngredient
            {
                Id = Guid.NewGuid(),
                MealId = meal.Id,
                ProductId = ingredientDto.ProductId,
                Amount = ingredientDto.Amount,
                Notes = ingredientDto.Notes,
                Order = ingredientDto.Order
            };
            
            meal.Ingredients.Add(ingredient);
        }

        await _dbContext.Meals.AddAsync(meal, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return meal.Id;
    }
}
