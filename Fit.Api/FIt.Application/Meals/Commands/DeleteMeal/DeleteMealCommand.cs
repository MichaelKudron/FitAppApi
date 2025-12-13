using MediatR;

namespace Fit.Application.Meals.Commands.DeleteMeal;

public class DeleteMealCommand : IRequest
{
    public Guid MealId { get; set; }
}
