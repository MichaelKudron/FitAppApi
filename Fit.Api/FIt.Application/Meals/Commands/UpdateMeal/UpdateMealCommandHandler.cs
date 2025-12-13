using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Meals.Commands.UpdateMeal;

public class UpdateMealCommandHandler : IRequestHandler<UpdateMealCommand>
{
    private readonly IFitDbContext _dbContext;
    private readonly IUserContext _userContext;

    public UpdateMealCommandHandler(IFitDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task Handle(UpdateMealCommand request, CancellationToken cancellationToken)
    {
        var currentUser = _userContext.GetCurrentUser();
        if (currentUser == null)
            throw new UnauthorizedAccessException("User not authenticated");

        var meal = await _dbContext.Meals
            .Include(m => m.Ingredients)
            .FirstOrDefaultAsync(m => m.Id == request.MealId, cancellationToken);

        if (meal == null)
            throw new Exception($"Meal with ID {request.MealId} not found");

        if (meal.UserId != currentUser.Id)
            throw new UnauthorizedAccessException("You can only update your own meals");

        // Aktualizuj podstawowe dane
        meal.Name = request.Name;
        meal.Description = request.Description;
        meal.ServingsCount = request.ServingsCount;
        meal.IsPublic = request.IsPublic;
        meal.UpdatedAt = DateTime.UtcNow;

        // Usuń stare składniki
        _dbContext.MealIngredients.RemoveRange(meal.Ingredients);

        // Dodaj nowe składniki
        meal.Ingredients.Clear();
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

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
