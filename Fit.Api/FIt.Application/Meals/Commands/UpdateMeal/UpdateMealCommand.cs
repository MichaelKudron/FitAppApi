using MediatR;

namespace Fit.Application.Meals.Commands.UpdateMeal;

public class UpdateMealCommand : IRequest
{
    public Guid MealId { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int ServingsCount { get; set; }
    public bool IsPublic { get; set; }
    
    public List<MealIngredientUpdateDto> Ingredients { get; set; } = new();
}

public class MealIngredientUpdateDto
{
    public Guid ProductId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public int Order { get; set; }
}
