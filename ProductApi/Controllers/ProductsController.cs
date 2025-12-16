using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
       
        private static readonly List<Product> _products =
        [
            new Product { Id = 1, Name = "iPhone 16", Price = 30000 },
        new Product { Id = 2, Name = "MacBook Pro", Price = 50000 },
        new Product { Id = 3, Name = "AirPods", Price = 5000 }
        ];

       
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
                return NotFound();

            return Ok(product);
        }

        
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_products);
        }
    }
}
