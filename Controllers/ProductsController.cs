using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query is required");

            var products = await _context.Products
                .Where(p => (p.Name != null && p.Name.Contains(query)) || 
                           (p.Description != null && p.Description.Contains(query)) ||
                           (p.Category != null && p.Category.Contains(query)))
                .Take(10)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Category,
                    p.ImageUrl,
                    p.ArEnabled
                })
                .ToListAsync();

            return Ok(products);
        }

[HttpGet("featured")]
public async Task<IActionResult> GetFeaturedProducts()
{
    var products = await Task.Run(() => // ✅ استخدم Task.Run للعمليات الثقيلة
    {
        return _context.Products
            .Where(p => p.IsFeatured && p.IsVisible)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.SalePrice,
                p.Category,
                p.ImageUrl,
                p.ArEnabled,
                p.Material,
                p.Brand,
                discountPercentage = p.SalePrice > 0 ? 
                    (int)((p.Price - p.SalePrice) / p.Price * 100) : 0
            })
            .AsEnumerable() // ⬅️ الانتقال إلى الذاكرة
            .OrderByDescending(p => (double)p.Price) // ⬅️ تحويل إلى double
            .Take(8)
            .ToList();
    });

    return Ok(products);
}

[HttpGet("{id}/WithImages")]
public async Task<IActionResult> GetProductWithImages(int id)
{
    var product = await _context.Products
        .Where(p => p.Id == id)
        .Select(p => new
        {
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.SalePrice,
            p.Category,
            p.ImageUrl, // الصورة الرئيسية (للتوافق)
            Images = p.Images.Select(i => new
            {
                i.Id,
                i.ImageUrl,
                FullUrl = $"{Request.Scheme}://{Request.Host}{i.ImageUrl}",
                i.FileName,
                i.FileSize,
                i.DisplayOrder,
                i.IsPrimary,
                i.UploadedAt
            }).OrderBy(i => i.DisplayOrder).ThenBy(i => i.Id).ToList(),
            p.ArEnabled,
            p.ArGlb,
            p.ArUsdz
        })
        .FirstOrDefaultAsync();

    if (product == null)
        return NotFound("Product not found");

    return Ok(product);
}

        [HttpGet("ar-enabled")]
        public async Task<IActionResult> GetArEnabledProducts()
        {
            var products = await _context.Products
                .Where(p => p.ArEnabled && p.IsVisible)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Category,
                    p.ImageUrl,
                    p.ArGlb,
                    p.ArUsdz
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            var products = await _context.Products
                .Where(p => p.Category == categoryName && p.IsVisible)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.SalePrice,
                    p.Description,
                    p.Material,
                    p.Brand,
                    p.ImageUrl,
                    p.ArEnabled,
                    p.StockQuantity,
                    isLowStock = p.StockQuantity <= p.AlertQuantity
                })
                .ToListAsync();

            if (!products.Any())
                return NotFound($"No products found in category: {categoryName}");

            return Ok(new
            {
                category = categoryName,
                totalProducts = products.Count,
                products
            });
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetProductsStats()
        {
            var totalProducts = await _context.Products.CountAsync();
            var arEnabledProducts = await _context.Products.CountAsync(p => p.ArEnabled);
            var featuredProducts = await _context.Products.CountAsync(p => p.IsFeatured);
            var lowStockProducts = await _context.Products.CountAsync(p => p.StockQuantity <= p.AlertQuantity);
            
            var categories = await _context.Products
                .Where(p => p.Category != null)
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    category = g.Key,
                    count = g.Count(),
                    arCount = g.Count(p => p.ArEnabled)
                })
                .ToListAsync();

            return Ok(new
            {
                totalProducts,
                arEnabledProducts,
                featuredProducts,
                lowStockProducts,
                categories
            });
        }

        [HttpGet("{id}/ar-details")]
        public async Task<IActionResult> GetProductARDetails(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id && p.ArEnabled)
                .Select(p => new
                {
                    p.Name,
                    p.Category,
                    p.ArGlb,
                    p.ArUsdz,
                    arInstructions = "Place in your space to view in AR",
                    supportedPlatforms = new[] { "iOS", "Android", "Web" },
                    scale = 1.0,
                    rotation = new { x = 0, y = 0, z = 0 },
                    position = new { x = 0, y = 0, z = 0 }
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound("Product not found or AR not enabled");

            return Ok(product);
        }

    [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts()
        {
            var products = await _context.Products
                .Where(p => p.StockQuantity <= p.AlertQuantity)
                .OrderBy(p => p.StockQuantity)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Category,
                    p.StockQuantity,
                    p.AlertQuantity,
                    p.Price,
                    status = p.StockQuantity == 0 ? "Out of Stock" : "Low Stock"
                })
                .ToListAsync();

            return Ok(new
            {
                totalLowStock = products.Count,
                products
            });
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Products
                .Where(p => p.Category != null)
                .Select(p => p.Category!)
                .Distinct()
                .ToListAsync();

            var categoriesWithCount = categories.Select(c => new
            {
                name = c,
                count = _context.Products.Count(p => p.Category == c),
                arCount = _context.Products.Count(p => p.Category == c && p.ArEnabled)
            }).ToList();

            return Ok(categoriesWithCount);
        }

        [HttpGet("new-arrivals")]
        public async Task<IActionResult> GetNewArrivals()
        {
            var products = await _context.Products
                .Where(p => p.IsVisible)
                .OrderByDescending(p => p.Id)
                .Take(10)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Category,
                    p.ImageUrl,
                    p.ArEnabled,
                    isNew = true
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Description,
                    p.Category,
                    p.Material,
                    p.Brand,
                    p.Price,
                    p.SalePrice,
                    p.StockQuantity,
                    p.IsFeatured,
                    p.ArEnabled,
                    p.ArGlb,
                    p.ArUsdz,
                    p.ImageUrl,
                    discount = p.SalePrice > 0 ? (int)((p.Price - p.SalePrice) / p.Price * 100) : 0,
                    isLowStock = p.StockQuantity <= p.AlertQuantity
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }
    }
}