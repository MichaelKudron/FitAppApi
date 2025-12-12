using Fit.Application.Interfaces;
using FIt.Application.Products.DTOs;
using MediatR;

namespace FIt.Application.Products.Commands.GetOrImportProductByBarcode;

public class GetOrImportProductByBarcodeCommandHandler
    : IRequestHandler<GetOrImportProductByBarcodeCommand, ProductDto?>
{
    private readonly IProductBarcodeService _productBarcodeService;

    public GetOrImportProductByBarcodeCommandHandler(IProductBarcodeService productBarcodeService)
    {
        _productBarcodeService = productBarcodeService;
    }

    public async Task<ProductDto?> Handle(
        GetOrImportProductByBarcodeCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productBarcodeService
            .GetOrImportByBarcodeAsync(request.Barcode, cancellationToken);

        if (product is null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Brand = product.Brand,
            Barcode = product.Barcode,
            Kcal = product.Kcal,
            Protein = product.Protein,
            Fat = product.Fat,
            Carbs = product.Carbs,
            Micronutrients = product.Micronutrients
                .Select(m => new MicronutrientDto
                {
                    Name = m.MicronutrientDefinition.Name,
                    Unit = m.MicronutrientDefinition.Unit,
                    Amount = m.Amount
                })
                .ToList()
        };
    }
}
