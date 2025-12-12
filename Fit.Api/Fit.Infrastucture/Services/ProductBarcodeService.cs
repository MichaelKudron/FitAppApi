using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using Fit.Domain.Enums;
using Fit.Domain.Interfaces;
using Fit.Infrastructure.External.OpenFoodFacts;
using System.Text.Json;

namespace Fit.Infrastructure.Services;

public class ProductBarcodeService : IProductBarcodeService
{
    private readonly IProductRepository _productRepository;
    private readonly IMicronutrientDefinitionRepository _micronutrientDefinitionRepository;
    private readonly OpenFoodFactsClient _openFoodFactsClient;

    public ProductBarcodeService(
        IProductRepository productRepository,
        IMicronutrientDefinitionRepository micronutrientDefinitionRepository,
        OpenFoodFactsClient openFoodFactsClient)
    {
        _productRepository = productRepository;
        _micronutrientDefinitionRepository = micronutrientDefinitionRepository;
        _openFoodFactsClient = openFoodFactsClient;
    }

    public async Task<Product?> GetOrImportByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            throw new ArgumentException("Barcode cannot be empty", nameof(barcode));

        barcode = barcode.Trim();

        // 1. Szukamy w bazie
        var existing = await _productRepository.FindProductByBarCodeAsync(barcode, ct);
        if (existing != null)
            return existing;

        // 2. Pobieramy z OpenFoodFacts
        var off = await _openFoodFactsClient.GetProductAsync(barcode, ct);
        if (off is null || off.status != 1 || off.product is null)
            return null;

        var p = off.product;
        var n = p.nutriments;

        // 3. Tworzymy nowy produkt z makro
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = p.product_name ?? $"Product {barcode}",
            Brand = p.brands,
            Barcode = barcode,
            BaseAmount = 100m,
            BaseUnit = ProductBaseUnit.Gram,
            Source = ProductSource.OpenFoodFacts,
            ExternalId = barcode,
            ExternalSyncedAtUtc = DateTimeOffset.UtcNow,
            ExternalRawJson = null
        };

        if (n != null)
        {
            product.Kcal = (decimal?)(n.EnergyKcal100g ?? 0) ?? 0;
            product.Protein = (decimal?)(n.Proteins100g ?? 0) ?? 0;
            product.Fat = (decimal?)(n.Fat100g ?? 0) ?? 0;
            product.Carbs = (decimal?)(n.Carbohydrates100g ?? 0) ?? 0;
        }

        // 4. Mikro – mapowanie na definicje + ProductMicronutrient
        if (n != null)
        {
            if (n != null)
            {
                var existingDefs = await _micronutrientDefinitionRepository.GetAllAsync(ct);
                var defsWithExternalKey = existingDefs
                    .Where(d => !string.IsNullOrEmpty(d.ExternalKey))
                    .ToList();

                foreach (var def in defsWithExternalKey)
                {
                    var externalKey = def.ExternalKey!; // np. "vitamin-c_100g"

                    if (!n.Additional.TryGetValue(externalKey, out var el))
                        continue;

                    if (el.ValueKind != JsonValueKind.Number)
                        continue;

                    var value = el.GetDouble();

                    var pm = new ProductMicronutrient
                    {
                        Id = Guid.NewGuid(),
                        Product = product,
                        MicronutrientDefinition = def,
                        Amount = (decimal)value // na 100 g
                    };

                    product.Micronutrients.Add(pm);
                }
            }

        }

        // 5. Zapis do bazy
        await _productRepository.AddAsync(product, ct);
        await _productRepository.SaveChangesAsync(ct);

        return product;
    }
}
