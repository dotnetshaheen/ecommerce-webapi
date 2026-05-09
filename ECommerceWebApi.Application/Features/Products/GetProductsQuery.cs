namespace ECommerceWebApi.Application.Features.Products;

public record GetProductsQuery : IQuery<IEnumerable<Product>>;

public class GetProductsHandler(IApplicationDbContext context) : IRequestHandler<GetProductsQuery, Result<IEnumerable<Product>>>
{
    public async Task<Result<IEnumerable<Product>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await context.Products.AsNoTracking().ToListAsync(cancellationToken);

        return Result<IEnumerable<Product>>.Success(products, "Products retrieved successfully");
    }
}
