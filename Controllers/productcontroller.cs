using Microsoft.AspNetCore.Mvc;
using SimpleApiWithControllers.Models;   // ← this line must be correct

namespace SimpleApiWithControllers.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products = new()
    {
        new() { Id = 1, Name = "Phone", Price = 4500m },
        new() { Id = 2, Name = "Laptop", Price = 22000m },
        new() { Id = 3, Name = "Headphones", Price = 1200m }
    };

    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        return Ok(_products);
    }

    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }
}