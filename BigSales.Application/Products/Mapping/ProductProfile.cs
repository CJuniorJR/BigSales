using AutoMapper;
using BigSales.Application.Products.CreateProduct;
using BigSales.Domain.Models;

namespace BigSales.Application.Products.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<CreateProductRequest, Product>();
    }
}
