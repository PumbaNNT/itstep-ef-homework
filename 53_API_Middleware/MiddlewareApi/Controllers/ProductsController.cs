using Microsoft.AspNetCore.Mvc;
using MiddlewareApi.Services;

namespace MiddlewareApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service, ILogger<ProductsController> logger) : ControllerBase
{
    [HttpGet]
    public IEnumerable<Product> GetAll() => service.GetAll();

    [HttpGet("{id:int}")]
    public ActionResult<Product> Get(int id)
    {
        var product = service.Get(id);
        return product == null ? NotFound() : product;
    }

    [HttpPost]
    public ActionResult<Product> Create(ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0)
            return BadRequest(new { error = "Назва обов'язкова, ціна має бути більшою за 0" });

        var product = service.Create(request);
        logger.LogInformation("Створено товар {@Product}", product);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
}
