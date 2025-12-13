using MediatR;

namespace Fit.Application.Products.Commands.AddProductServing;

public class AddProductServingCommand : IRequest<Guid>
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = default!; // np. "porcja", "sztuka", "łyżka"
    public decimal AmountInBaseUnits { get; set; } // np. 30 (gram)
    public bool IsDefault { get; set; } = false;
}
