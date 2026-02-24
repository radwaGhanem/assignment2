using Microsoft.AspNetCore.Mvc;
using SimpleApiWithControllers.Models;   // ← make sure this namespace matches your Product.cs

namespace SimpleApiWithControllers.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Fake data (same style as your ProductsController)
    private static readonly List<User> _users = new()
    {
        new() { Id = 1, Name = "Ahmed", Email = "ahmed@example.com" },
        new() { Id = 2, Name = "Sara", Email = "sara@demo.com" },
        new() { Id = 3, Name = "Radwa", Email = "rad@site.eg" },
        new() { Id = 4, Name = "Radwa", Email = "radwa.cairo@example.com" }
    };

    // GET: api/users
    [HttpGet]
    public ActionResult<List<User>> GetAll()
    {
        return Ok(_users);
    }

    // GET: api/users/1   or   api/users/4
    [HttpGet("{id}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }
}