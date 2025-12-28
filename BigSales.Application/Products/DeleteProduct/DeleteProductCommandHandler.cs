using BigSales.Application.Shared;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.DeleteProduct;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<Unit>>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<Unit>> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.productId, cancellationToken);

        if (product is null)
            return Result<Unit>.Failure();

        await _repository.DeleteAsync(product.Id, cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}
