using Microsoft.AspNetCore.Mvc;
using CosmeticsAPI.Models;

namespace CosmeticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        // giả lập database (list tạm)
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Lipstick", Price = 10, Image = "/images/card1.jpg" },
            new Product { Id = 2, Name = "Serum", Price = 20, Image = "/images/card2.jpg" }
        };

        // GET
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(products);
        }

        // POST
        [HttpPost]
        public IActionResult Create(Product p)
        {
            p.Id = products.Count + 1;
            products.Add(p);
            return Ok(p);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = products.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            products.Remove(item);
            return Ok();
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product p)
        {
            var item = products.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            item.Name = p.Name;
            item.Price = p.Price;
            item.Image = p.Image;

            return Ok(item);
        }
    }
}