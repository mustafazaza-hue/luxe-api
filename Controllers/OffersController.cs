using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OffersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Offers
        [HttpGet]
        public async Task<IActionResult> GetOffers(
            [FromQuery] string? category = null,
            [FromQuery] bool? isActive = true,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _context.Offers.AsQueryable();

            // التصفية حسب الفئة
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                query = query.Where(o => o.Category == category);
            }

            // التصفية حسب الحالة النشطة
            if (isActive.HasValue)
            {
                query = query.Where(o => o.IsActive == isActive.Value);
            }

            // ترتيب حسب الصلاحية (الأقرب للانتهاء أولاً)
            query = query.OrderBy(o => o.ValidTo);

            // Pagination
            var totalCount = await query.CountAsync();
            var offers = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // المنتجات المتعلقة بالعروض (يمكن ربطها)
            var offerIds = offers.Select(o => o.Id).ToList();
            var relatedProducts = await _context.Products
                .Where(p => p.IsVisible && p.IsFeatured)
                .Take(5)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    p.Price,
                    p.SalePrice,
                    p.ImageUrl,
                    p.ArEnabled
                })
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                offers,
                relatedProducts
            });
        }

        // GET: api/Offers/Active
        [HttpGet("Active")]
        public async Task<IActionResult> GetActiveOffers()
        {
            var currentDate = DateTime.UtcNow;
            var offers = await _context.Offers
                .Where(o => o.IsActive && 
                           o.ValidFrom <= currentDate && 
                           o.ValidTo >= currentDate)
                .OrderByDescending(o => o.DiscountPercentage)
                .Take(5)
                .ToListAsync();

            return Ok(offers);
        }

        // GET: api/Offers/ForProduct/{productId}
        [HttpGet("ForProduct/{productId}")]
        public async Task<IActionResult> GetOffersForProduct(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return NotFound("Product not found");

            var currentDate = DateTime.UtcNow;
            var offers = await _context.Offers
                .Where(o => o.IsActive && 
                           o.ValidFrom <= currentDate && 
                           o.ValidTo >= currentDate &&
                           (o.Category == "All" || o.Category == product.Category))
                .ToListAsync();

            return Ok(new
            {
                productName = product.Name,
                productCategory = product.Category,
                applicableOffers = offers
            });
        }

        // GET: api/Offers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOffer(int id)
        {
            var offer = await _context.Offers
                .Include(o => o.Products) // إذا كان هناك علاقة Many-to-Many
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offer == null) 
                return NotFound();

            // المنتجات المتعلقة بهذا العرض
            var relatedProducts = await _context.Products
                .Where(p => p.IsVisible && p.Category == offer.Category)
                .Take(6)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.SalePrice,
                    p.ImageUrl
                })
                .ToListAsync();

            return Ok(new
            {
                offer,
                relatedProducts,
                expiresInDays = (offer.ValidTo - DateTime.UtcNow).Days
            });
        }

        // POST: api/Offers
        [HttpPost]
        public async Task<IActionResult> CreateOffer(Offer offer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Offers.Add(offer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOffer), new { id = offer.Id }, offer);
        }

        // PUT: api/Offers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffer(int id, Offer offer)
        {
            if (id != offer.Id) 
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(offer).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Offers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer == null) 
                return NotFound();

            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف العرض بنجاح", deletedOfferId = id });
        }

        // GET: api/Offers/Stats
        [HttpGet("Stats")]
        public async Task<IActionResult> GetOfferStats()
        {
            var currentDate = DateTime.UtcNow;
            
            var totalOffers = await _context.Offers.CountAsync();
            var activeOffers = await _context.Offers
                .CountAsync(o => o.IsActive && o.ValidFrom <= currentDate && o.ValidTo >= currentDate);
            
            var expiredOffers = await _context.Offers
                .CountAsync(o => o.ValidTo < currentDate);
            
            var upcomingOffers = await _context.Offers
                .CountAsync(o => o.ValidFrom > currentDate);
            
            var categories = await _context.Offers
                .Where(o => o.Category != null)
                .GroupBy(o => o.Category!)
                .Select(g => new
                {
                    category = g.Key,
                    count = g.Count(),
                    avgDiscount = g.Average(o => o.DiscountPercentage)
                })
                .ToListAsync();

            return Ok(new
            {
                totalOffers,
                activeOffers,
                expiredOffers,
                upcomingOffers,
                categories
            });
        }
    }
}