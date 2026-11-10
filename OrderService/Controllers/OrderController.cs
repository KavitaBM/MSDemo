using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly HttpClient obj;

        public OrderController(IHttpClientFactory factory)
        {
            obj = factory.CreateClient();
        }
        public async Task<IActionResult> GetOrder()
        {
            var products = await obj.GetStringAsync("https://localhost:44345/api/product");
            return Ok(new
            {
                Message = "Order created successfully...",
                ProductData = products
            });

        }
    }

}
