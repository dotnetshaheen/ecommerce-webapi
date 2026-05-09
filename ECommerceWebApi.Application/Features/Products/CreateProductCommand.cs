namespace ECommerceWebApi.Application.Features.Products;

public record CreateProductCommand(string Name, string Description, decimal Price, int Stock) : ICommand<int>;

public class CreateProductHandler(IApplicationDbContext context) : IRequestHandler<CreateProductCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(product.Id, "Product created successfully");
    }
}
