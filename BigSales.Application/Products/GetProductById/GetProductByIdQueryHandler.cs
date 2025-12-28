using BigSales.Application.Shared;
using BigSales.Domain.Models;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Result<Product?>>
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Product?>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null) 
            return Result<Product?>.Failure();

        return Result<Product?>.Success(product);
    }
}
