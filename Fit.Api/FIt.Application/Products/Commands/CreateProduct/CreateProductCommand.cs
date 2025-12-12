using FIt.Application.Products.DTOs;
using MediatR;

namespace Fit.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(CreateProductRequest Request)
    : IRequest<ProductDto>;
