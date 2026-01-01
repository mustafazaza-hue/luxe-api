using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Dashboard/Summary
        [HttpGet("Summary")]
        public async Task<ActionResult<DashboardSummary>> GetDashboardSummary()
        {
            try
            {
                var summary = new DashboardSummary
                {
                    TotalProducts = await _context.Products.CountAsync(),
                    TotalOrders = await _context.Orders.CountAsync(),
                    TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount),
                    TotalReviews = await _context.Reviews.CountAsync(),
                    OutOfStockProducts = await _context.Products
                        .Where(p => p.StockQuantity <= 0)
                        .CountAsync(),
                    LowStockProducts = await _context.Products
                        .Where(p => p.StockQuantity > 0 && p.StockQuantity <= p.AlertQuantity)
                        .CountAsync(),
                    FeaturedProducts = await _context.Products
                        .Where(p => p.IsFeatured)
                        .CountAsync(),
                    ArEnabledProducts = await _context.Products
                        .Where(p => p.ArEnabled)
                        .CountAsync()
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب الإحصائيات: {ex.Message}");
            }
        }

        // GET: api/Dashboard/CategoryStats
        [HttpGet("CategoryStats")]
        public async Task<ActionResult<IEnumerable<CategoryStats>>> GetCategoryStats()
        {
            try
            {
                var stats = await _context.Products
                    .GroupBy(p => p.Category)
                    .Select(g => new CategoryStats
                    {
                        CategoryName = g.Key,
                        ProductCount = g.Count(),
                        TotalStock = g.Sum(p => p.StockQuantity),
                        AveragePrice = g.Average(p => p.SalePrice > 0 ? p.SalePrice : p.Price) ?? 0,
                        FeaturedCount = g.Count(p => p.IsFeatured),
                        ArEnabledCount = g.Count(p => p.ArEnabled)
                    })
                    .OrderByDescending(s => s.ProductCount)
                    .ToListAsync();

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب إحصائيات الفئات: {ex.Message}");
            }
        }

        // GET: api/Dashboard/StockAlerts
        [HttpGet("StockAlerts")]
        public async Task<ActionResult<IEnumerable<Product>>> GetStockAlerts()
        {
            try
            {
                var alerts = await _context.Products
                    .Where(p => p.StockQuantity <= p.AlertQuantity)
                    .OrderBy(p => p.StockQuantity)
                    .Take(10)
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.SKU,
                        p.Category,
                        p.StockQuantity,
                        p.AlertQuantity,
                        p.ImageUrl,
                        Status = p.StockQuantity == 0 ? "Out of Stock" : "Low Stock"
                    })
                    .ToListAsync();

                return Ok(alerts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب تنبيهات المخزون: {ex.Message}");
            }
        }

        // GET: api/Dashboard/TopSelling
        [HttpGet("TopSelling")]
        public async Task<ActionResult<IEnumerable<object>>> GetTopSellingProducts()
        {
            try
            {
                var topSelling = await _context.TopSellingProducts
                    .OrderByDescending(t => t.SoldQuantity)
                    .Take(10)
                    .Select(t => new
                    {
                        t.ProductName,
                        t.Category,
                        t.Price,
                        t.SoldQuantity,
                        TotalRevenue = t.Price * t.SoldQuantity
                    })
                    .ToListAsync();

                return Ok(topSelling);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب المنتجات الأكثر مبيعاً: {ex.Message}");
            }
        }

        // GET: api/Dashboard/RevenueTrend
        [HttpGet("RevenueTrend")]
        public async Task<ActionResult<IEnumerable<RevenueTrend>>> GetRevenueTrend()
        {
            try
            {
                // محاكاة بيانات الإيرادات للـ 7 أيام الماضية
                var trends = new List<RevenueTrend>();
                var random = new Random();
                
                for (int i = 6; i >= 0; i--)
                {
                    var date = DateTime.Now.AddDays(-i).Date;
                    trends.Add(new RevenueTrend
                    {
                        Date = date,
                        Revenue = random.Next(5000, 15000),
                        OrdersCount = random.Next(15, 45),
                        AverageOrderValue = random.Next(350, 850)
                    });
                }

                return Ok(trends);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب اتجاهات الإيرادات: {ex.Message}");
            }
        }
    }

    // فئات المساعدة
    public class DashboardSummary
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalReviews { get; set; }
        public int OutOfStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int FeaturedProducts { get; set; }
        public int ArEnabledProducts { get; set; }
    }

    public class CategoryStats
    {
        public string? CategoryName { get; set; }
        public int ProductCount { get; set; }
        public int TotalStock { get; set; }
        public decimal AveragePrice { get; set; }
        public int FeaturedCount { get; set; }
        public int ArEnabledCount { get; set; }
    }

    public class RevenueTrend
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int OrdersCount { get; set; }
        public decimal AverageOrderValue { get; set; }
    }
}