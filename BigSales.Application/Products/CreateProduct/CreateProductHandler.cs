using AutoMapper;
using BigSales.Domain.Models;
using BigSales.Domain.Repositories.Interfaces;
using MediatR;

namespace BigSales.Application.Products.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public CreateProductHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request.Request);

        await _repository.AddAsync(product, cancellationToken);

        return new CreateProductResponse(product);
    }
}
