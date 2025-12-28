using BigSales.Application.Shared;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<Unit>>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<Unit>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var productRequest = command.request;

        var product = await _repository.GetByIdAsync(productRequest.productId, cancellationToken);

        if (product is null)
            return Result<Unit>.Failure();

        product.Update(
            productRequest.Name,
            productRequest.Description,
            productRequest.Price,
            productRequest.Stock
        );

        await _repository.UpdateAsync(product, cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}
