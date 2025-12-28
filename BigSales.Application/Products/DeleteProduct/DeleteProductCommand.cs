using BigSales.Application.Shared;
using MediatR;

namespace BigSales.Application.Products.DeleteProduct;

public record DeleteProductCommand(Guid productId) : IRequest<Result<Unit>>;
