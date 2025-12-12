using FIt.Application.Products.DTOs;
using MediatR;

namespace FIt.Application.Products.Commands.GetOrImportProductByBarcode;

public sealed record GetOrImportProductByBarcodeCommand(string Barcode)
    : IRequest<ProductDto?>;
