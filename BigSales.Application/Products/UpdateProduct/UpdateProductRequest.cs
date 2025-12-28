namespace BigSales.Application.Products.UpdateProduct;

public record UpdateProductRequest(
    Guid productId,
    string Name,
    string Description,
    decimal Price,
    int Stock);