using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductCatalogService productCatalogService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CatalogProductResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CatalogProductResponse>>> GetProducts(
        [FromQuery] string? category,
        CancellationToken cancellationToken)
    {
        var products = await productCatalogService.GetProductsAsync(category, cancellationToken);
        return Ok(products);
    }
}
