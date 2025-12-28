using AutoMapper;
using BigSales.Application.Shared;
using BigSales.Domain.Models;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request.Request);

        await _repository.AddAsync(product, cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}
