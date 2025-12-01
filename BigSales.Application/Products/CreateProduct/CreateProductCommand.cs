using MediatR;

namespace BigSales.Application.Products.CreateProduct;

public record CreateProductCommand(CreateProductRequest Request) : IRequest<CreateProductResponse>;