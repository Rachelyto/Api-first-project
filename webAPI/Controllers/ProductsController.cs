using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService productService;
        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<IEnumerable<Product>> Get(string? name, int? minPrice, int? maxPrice, string? desc, [FromQuery] int[]? categoriesId, int position = 1, int skip = 8)
        {
            return await productService.GetAllProducts(name, minPrice, maxPrice, desc, categoriesId, position, skip);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        //The assignment asks all functions to use async/await: return Task<string> and await the service call
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProductsController>
        [HttpPost]
        //The assignment asks all functions to use async/await: return Task<IActionResult> and await the service call
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        //The assignment asks all functions to use async/await: return Task<IActionResult> and await the service call
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
