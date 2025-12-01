using BigSales.Domain.Models;
using MediatR;

namespace BigSales.Application.Products.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;
