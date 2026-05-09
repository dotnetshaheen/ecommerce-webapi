namespace ECommerceWebApi.Application.Features.Products;

public record CreateProductCommand(string Name, string Description, decimal Price, int Stock) : ICommand<int>;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Placeholder for database logic
        return await Task.FromResult(Result<int>.Success(1, "Product created successfully"));
    }
}
