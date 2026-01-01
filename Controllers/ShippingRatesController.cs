using Luxe.Api.Entities;
using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Luxe.Api.Dtos;
using Luxe.Api.DTOs;


namespace Luxe.Api.Controllers
{
    [ApiController]
    [Route("api/admin/shipping-rates")]
    public class ShippingRatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShippingRatesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.ShippingRates.ToList());
        }

        [HttpPost]
        public IActionResult Create(CreateShippingRateDto dto)
        {
            var rate = new ShippingRate
            {
                Region = dto.Region,
                MinWeight = dto.MinWeight,
                MaxWeight = dto.MaxWeight,
                Price = dto.Price
            };

            _context.ShippingRates.Add(rate);
            _context.SaveChanges();

            return Ok(rate);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateShippingRateDto dto)
        {
            var rate = _context.ShippingRates.Find(id);
            if (rate == null)
                return NotFound();

            rate.Region = dto.Region;
            rate.MinWeight = dto.MinWeight;
            rate.MaxWeight = dto.MinWeight;
            rate.Price = dto.Price;

            _context.SaveChanges();
            return Ok(rate);
        }
    }

    public class UpdateShippingRateDto
    {
        public string Region { get; internal set; }
        public decimal MinWeight { get; internal set; }
        public decimal Price { get; internal set; }
    }
}
