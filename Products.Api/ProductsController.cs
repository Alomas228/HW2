using Microsoft.AspNetCore.Mvc;

namespace Products.Api;

[ApiController]
[Route("api/products")]
public class ProductsController(ProductCatalog catalog) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreatedProduct>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<CreatedProduct> Create(CreateProductRequest request)
    {
        int id = catalog.Create(request);
        return CreatedAtAction(nameof(Get), new { id }, new CreatedProduct(id));
    }

    [HttpGet]
    [ProducesResponseType<ProductPage>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<ProductPage> List([FromQuery] ProductQuery query)
    {
        return catalog.List(query);
    }

    [HttpGet("{id}")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<Product> Get(int id)
    {
        return catalog.Get(id);
    }
}
