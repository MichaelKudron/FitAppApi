using Fit.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Meals.Commands.DeleteMeal;

public class DeleteMealCommandHandler : IRequestHandler<DeleteMealCommand>
{
    private readonly IFitDbContext _dbContext;
    private readonly IUserContext _userContext;

    public DeleteMealCommandHandler(IFitDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task Handle(DeleteMealCommand request, CancellationToken cancellationToken)
    {
        var currentUser = _userContext.GetCurrentUser();
        if (currentUser == null)
            throw new UnauthorizedAccessException("User not authenticated");

        var meal = await _dbContext.Meals
            .FirstOrDefaultAsync(m => m.Id == request.MealId, cancellationToken);

        if (meal == null)
            throw new Exception($"Meal with ID {request.MealId} not found");

        // Sprawdź czy użytkownik jest właścicielem
        if (meal.UserId != currentUser.Id)
            throw new UnauthorizedAccessException("You can only delete your own meals");

        // Sprawdź czy danie nie jest używane w dzienniku
        var isUsedInDiary = await _dbContext.FoodDiaryEntries
            .AnyAsync(e => e.MealId == request.MealId, cancellationToken);

        if (isUsedInDiary)
            throw new InvalidOperationException("Cannot delete meal that is used in food diary entries");

        _dbContext.Meals.Remove(meal);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
