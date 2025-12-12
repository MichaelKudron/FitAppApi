using FIt.Application.Interfaces;
using FIt.Application.Products.Commands.GetOrImportProductByBarcode;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BarcodeController : ControllerBase
{
    private readonly IBarcodeReaderService _barcodeReaderService;
    private readonly IMediator _mediator;

    public BarcodeController(
        IBarcodeReaderService barcodeReaderService,
        IMediator mediator)
    {
        _barcodeReaderService = barcodeReaderService;
        _mediator = mediator;
    }

    /// <summary>
    /// Odczytuje kod kreskowy ze zdjęcia i zwraca sam barcode + format.
    /// </summary>
    [HttpPost("read")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Read(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Brakuje pliku 'file'.");

        await using var stream = file.OpenReadStream();
        var result = await _barcodeReaderService.ReadAsync(stream, ct);

        if (result is null)
            return NotFound(new { message = "Nie wykryto żadnego kodu kreskowego." });

        var (barcode, format) = result.Value;

        return Ok(new
        {
            barcode,
            format
        });
    }

    /// <summary>
    /// Odczytuje barcode ze zdjęcia, a następnie
    /// szuka/ściąga produkt (DB + OpenFoodFacts) i zwraca ProductDto.
    /// </summary>
    [HttpPost("scan-product")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ScanProduct(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Brakuje pliku 'file'.");

        await using var stream = file.OpenReadStream();
        var readResult = await _barcodeReaderService.ReadAsync(stream, ct);

        if (readResult is null)
            return NotFound(new { message = "Nie wykryto żadnego kodu kreskowego." });

        var (barcode, _) = readResult.Value;

        var command = new GetOrImportProductByBarcodeCommand(barcode);
        var productDto = await _mediator.Send(command, ct);

        if (productDto is null)
        {
            return Ok(new
            {
                barcode,
                found = false,
                message = "Brak produktu w bazie i w OpenFoodFacts."
            });
        }

        return Ok(new
        {
            barcode,
            found = true,
            product = productDto
        });
    }
}
