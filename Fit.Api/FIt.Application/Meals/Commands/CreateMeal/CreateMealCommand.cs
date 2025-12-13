using MediatR;

namespace Fit.Application.Meals.Commands.CreateMeal;

public class CreateMealCommand : IRequest<Guid>
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int ServingsCount { get; set; } = 1;
    public bool IsPublic { get; set; } = false;
    
    // Lista składników
    public List<MealIngredientDto> Ingredients { get; set; } = new();
}

public class MealIngredientDto
{
    public Guid ProductId { get; set; }
    public decimal Amount { get; set; } // w gramach/ml
    public string? Notes { get; set; }
    public int Order { get; set; }
}
