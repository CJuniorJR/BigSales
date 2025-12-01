namespace BigSales.Application.Products.CreateProduct;

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    int Stock);