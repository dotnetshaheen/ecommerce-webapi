namespace ECommerceWebApi.Application.Features.Products;

public record GetProductsQuery : IQuery<IEnumerable<Product>>;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, Result<IEnumerable<Product>>>
{
    public async Task<Result<IEnumerable<Product>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Smartphone", Price = 25000, Stock = 10 },
            new Product { Id = 2, Name = "Laptop", Price = 75000, Stock = 5 }
        };

        return await Task.FromResult(Result<IEnumerable<Product>>.Success(products, "Products retrieved successfully"));
    }
}
