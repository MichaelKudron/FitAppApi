using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using Fit.Domain.Interfaces;
using MediatR;

namespace Fit.Application.Products.Commands.AddProductServing;

public class AddProductServingCommandHandler : IRequestHandler<AddProductServingCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    private readonly IFitDbContext _dbContext;

    public AddProductServingCommandHandler(
        IProductRepository productRepository,
        IFitDbContext dbContext)
    {
        _productRepository = productRepository;
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(AddProductServingCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new Exception($"Product with ID {request.ProductId} not found");

        // Jeśli IsDefault = true, to odznacz inne jako default
        if (request.IsDefault)
        {
            foreach (var serving in product.Servings)
            {
                serving.IsDefault = false;
            }
        }

        var newServing = new ProductServing
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            Name = request.Name,
            AmountInBaseUnits = request.AmountInBaseUnits,
            IsDefault = request.IsDefault
        };

        // Dodaj bezpośrednio do DbSet zamiast do kolekcji
        await _dbContext.ProductServings.AddAsync(newServing, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return newServing.Id;
    }
}
