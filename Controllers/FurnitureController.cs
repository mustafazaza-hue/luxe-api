using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FurnitureController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FurnitureController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Furniture/Products
        [HttpGet("Products")]
        public async Task<IActionResult> GetFurnitureProducts()
        {
            var products = await _context.FurnitureProducts.ToListAsync();
            return Ok(products);
        }

        // GET: api/Furniture/Categories
        [HttpGet("Categories")]
        public async Task<IActionResult> GetFurnitureCategories()
        {
            var categories = await _context.FurnitureCategories.ToListAsync();
            return Ok(categories);
        }

        // GET: api/Furniture/Products/5
        [HttpGet("Products/{id}")]
        public async Task<IActionResult> GetFurnitureProduct(int id)
        {
            var product = await _context.FurnitureProducts.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/Furniture/Products
        [HttpPost("Products")]
        public async Task<IActionResult> CreateFurnitureProduct(FurnitureProduct product)
        {
            _context.FurnitureProducts.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetFurnitureProduct), new { id = product.Id }, product);
        }

        // PUT: api/Furniture/Products/5
        [HttpPut("Products/{id}")]
        public async Task<IActionResult> UpdateFurnitureProduct(int id, FurnitureProduct product)
        {
            if (id != product.Id) return BadRequest();
            
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // DELETE: api/Furniture/Products/5
        [HttpDelete("Products/{id}")]
        public async Task<IActionResult> DeleteFurnitureProduct(int id)
        {
            var product = await _context.FurnitureProducts.FindAsync(id);
            if (product == null) return NotFound();
            
            _context.FurnitureProducts.Remove(product);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }
    }
}