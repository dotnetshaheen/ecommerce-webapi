using ECommerceWebApi.Application.Features.Products;

namespace ECommerceWebApi.Api.Controllers;

public class ProductsController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return Ok(await Mediator.Send(new GetProductsQuery()));
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateProduct(CreateProductCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
