using Fit.Application.Features.Account;
using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using Fit.Domain.Enums;
using Fit.Domain.Interfaces;
using FIt.Application.Products.DTOs;
using MediatR;

namespace Fit.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IMicronutrientDefinitionRepository _micronutrientDefinitionRepository;
    private readonly IUserContext _userContext;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IMicronutrientDefinitionRepository micronutrientDefinitionRepository,
        IUserContext userContext)
    {
        _productRepository = productRepository;
        _micronutrientDefinitionRepository = micronutrientDefinitionRepository;
        _userContext = userContext;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Request;

        // Owner z kontekstu usera (jak masz)
        var user = _userContext.GetCurrentUser(); // dopasuj do swojej implementacji
        Guid? ownerId = user?.Id;

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Brand = dto.Brand,
            Barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim(),
            BaseAmount = dto.BaseAmount <= 0 ? 100m : dto.BaseAmount,
            BaseUnit = dto.BaseUnit,
            Kcal = dto.Kcal,
            Protein = dto.Protein,
            Fat = dto.Fat,
            Carbs = dto.Carbs,
            Fiber = dto.Fiber,
            Sugar = dto.Sugar,
            SaturatedFat = dto.SaturatedFat,
            Salt = dto.Salt,
            OwnerUserId = ownerId,
            IsPublic = false, // na razie lokalny produkt usera
            Source = ProductSource.Manual
        };

        // Mikro
        if (dto.Micronutrients is { Count: > 0 })
        {
            var allDefs = await _micronutrientDefinitionRepository.GetAllAsync(cancellationToken);
            var defsById = allDefs.ToDictionary(d => d.Id, d => d);

            foreach (var micro in dto.Micronutrients)
            {
                if (!defsById.TryGetValue(micro.MicronutrientDefinitionId, out var def))
                    continue; // możesz też rzucić wyjątkiem jeśli chcesz walidację

                if (micro.Amount <= 0)
                    continue;

                var pm = new ProductMicronutrient
                {
                    Id = Guid.NewGuid(),
                    Product = product,
                    MicronutrientDefinition = def,
                    Amount = micro.Amount
                };

                product.Micronutrients.Add(pm);
            }
        }

        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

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
