using BigSales.Application.Shared;
using MediatR;

namespace BigSales.Application.Products.UpdateProduct;

public record UpdateProductCommand(UpdateProductRequest request) : IRequest<Result<Unit>>;
