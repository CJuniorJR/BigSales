using BigSales.Domain.Models;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (product == null) return null;
        return product;
    }
}
