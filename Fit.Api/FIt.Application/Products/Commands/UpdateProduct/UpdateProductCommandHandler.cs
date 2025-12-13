using Fit.Domain.Interfaces;
using MediatR;

namespace Fit.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product == null)
        {
            return false;
        }

        product.Name = request.Name;
        product.Kcal = request.Kcal;
        product.Protein = request.Protein;
        product.Carbs = request.Carbs;
        product.Fat = request.Fat;

        await _productRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
