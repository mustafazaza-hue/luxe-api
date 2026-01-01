using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingCarriersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShippingCarriersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ShippingCarriers
        [HttpGet]
        public async Task<IActionResult> GetShippingCarriers()
        {
            var carriers = await _context.ShippingCarriers.ToListAsync();
            return Ok(carriers);
        }

        // GET: api/ShippingCarriers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetShippingCarrier(int id)
        {
            var carrier = await _context.ShippingCarriers.FindAsync(id);
            if (carrier == null) return NotFound();
            return Ok(carrier);
        }

        // POST: api/ShippingCarriers
        [HttpPost]
        public async Task<IActionResult> CreateShippingCarrier(ShippingCarrier carrier)
        {
            _context.ShippingCarriers.Add(carrier);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetShippingCarrier), new { id = carrier.Id }, carrier);
        }

        // PUT: api/ShippingCarriers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShippingCarrier(int id, ShippingCarrier carrier)
        {
            if (id != carrier.Id) return BadRequest();
            
            _context.Entry(carrier).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // DELETE: api/ShippingCarriers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShippingCarrier(int id)
        {
            var carrier = await _context.ShippingCarriers.FindAsync(id);
            if (carrier == null) return NotFound();
            
            _context.ShippingCarriers.Remove(carrier);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }
    }
}