using BigSales.Application.Shared;
using BigSales.Domain.Models;
using MediatR;

namespace BigSales.Application.Products.CreateProduct;

public record CreateProductCommand(CreateProductRequest Request) : IRequest<Result<Guid>>;