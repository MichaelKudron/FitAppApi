using Fit.Domain.Entities;

namespace Fit.Application.Interfaces;

public interface IProductBarcodeService
{
    /// <summary>
    /// Zwraca produkt po barcode:
    /// - najpierw próbuje znaleźć w bazie,
    /// - jeśli nie ma, pobiera z zewnętrznego API (np. OpenFoodFacts),
    ///   dodaje do bazy i zwraca,
    /// - może zwrócić null, jeśli nie ma także zewnętrznie.
    /// </summary>
    Task<Product?> GetOrImportByBarcodeAsync(string barcode, CancellationToken ct = default);
}
