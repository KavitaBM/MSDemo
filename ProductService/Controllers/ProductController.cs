using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Models;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product(){ ProductID=101,ProductName="laptop", Price=50000},
                new Product(){ ProductID=102,ProductName="tab", Price=60000},
                new Product(){ ProductID=103,ProductName="mobile", Price=55000}
            };
            return Ok(products);
        }
    }
}
