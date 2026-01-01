using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Analytics/Dashboard
        [HttpGet("Dashboard")]
        public async Task<ActionResult> GetDashboardStats(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            startDate ??= DateTime.Now.AddDays(-30);
            endDate ??= DateTime.Now;

            var orders = await _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate)
                .ToListAsync();

            var products = await _context.Products.ToListAsync();
            var reviews = await _context.Reviews.ToListAsync();

            return Ok(new
            {
                // إحصائيات المبيعات
                SalesStats = new
                {
                    TotalRevenue = orders.Sum(o => o.TotalAmount),
                    TotalOrders = orders.Count,
                    AverageOrderValue = orders.Any() ? orders.Average(o => o.TotalAmount) : 0,
                    PendingOrders = orders.Count(o => o.Status == Luxe.Api.Enums.OrderStatus.Pending),
                    CompletedOrders = orders.Count(o => o.Status == Luxe.Api.Enums.OrderStatus.Completed)
                },

                // إحصائيات المنتجات
                ProductStats = new
                {
                    TotalProducts = products.Count,
                    LowStockProducts = products.Count(p => p.StockQuantity <= p.AlertQuantity),
                    OutOfStockProducts = products.Count(p => p.StockQuantity == 0),
                    FeaturedProducts = products.Count(p => p.IsFeatured)
                },

                // إحصائيات العملاء والتقييمات
                CustomerStats = new
                {
                    TotalReviews = reviews.Count,
                    AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                    PendingReviews = reviews.Count(r => r.Status == Luxe.Api.Enums.ReviewStatus.Pending)
                },

                // إحصائيات AR
                ArStats = new
                {
                    ArEnabledProducts = products.Count(p => p.ArEnabled),
                    ArAdoptionRate = products.Any() ? (products.Count(p => p.ArEnabled) * 100.0 / products.Count) : 0
                },

                Period = new
                {
                    StartDate = startDate.Value.ToString("yyyy-MM-dd"),
                    EndDate = endDate.Value.ToString("yyyy-MM-dd")
                }
            });
        }

        // GET: api/Analytics/RevenueTrend
        [HttpGet("RevenueTrend")]
        public async Task<ActionResult> GetRevenueTrend(
            [FromQuery] string period = "monthly") // daily, weekly, monthly
        {
            var endDate = DateTime.Now;
            var startDate = period switch
            {
                "daily" => endDate.AddDays(-30),
                "weekly" => endDate.AddDays(-90),
                "monthly" => endDate.AddMonths(-12),
                _ => endDate.AddMonths(-12)
            };

            var trends = new List<object>();
            var current = startDate;

            while (current <= endDate)
            {
                DateTime periodStart, periodEnd;
                string label;

                switch (period)
                {
                    case "daily":
                        periodStart = current.Date;
                        periodEnd = current.Date.AddDays(1).AddSeconds(-1);
                        label = current.ToString("MMM dd");
                        current = current.AddDays(1);
                        break;

                    case "weekly":
                        periodStart = current.Date;
                        periodEnd = current.AddDays(7).Date.AddSeconds(-1);
                        label = $"W{GetWeekNumber(current)} {current:MMM}";
                        current = current.AddDays(7);
                        break;

                    default: // monthly
                        periodStart = new DateTime(current.Year, current.Month, 1);
                        periodEnd = periodStart.AddMonths(1).AddSeconds(-1);
                        label = current.ToString("MMM yyyy");
                        current = current.AddMonths(1);
                        break;
                }

                var revenue = await _context.Orders
                    .Where(o => o.CreatedAt >= periodStart && o.CreatedAt <= periodEnd)
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

                var ordersCount = await _context.Orders
                    .Where(o => o.CreatedAt >= periodStart && o.CreatedAt <= periodEnd)
                    .CountAsync();

                trends.Add(new
                {
                    Period = label,
                    Revenue = revenue,
                    Orders = ordersCount,
                    AverageOrderValue = ordersCount > 0 ? revenue / ordersCount : 0
                });
            }

            return Ok(trends);
        }

        // GET: api/Analytics/TopProducts
        [HttpGet("TopProducts")]
        public async Task<ActionResult> GetTopProducts(
            [FromQuery] int limit = 10,
            [FromQuery] string sortBy = "revenue") // revenue, quantity, rating
        {
            var query = _context.Products.AsQueryable();

            // هذا مثال مبسط - في التطبيق الحقيقي سيكون لديك بيانات مبيعات فعلية
            var products = await query
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    p.Price,
                    p.StockQuantity,
                    p.ImageUrl,
                    // محاكاة بيانات المبيعات للعرض
                    SoldQuantity = new Random().Next(10, 500),
                    Revenue = p.Price * new Random().Next(10, 500),
                    AverageRating = _context.Reviews
                        .Where(r => r.ProductName == p.Name && r.Status == Luxe.Api.Enums.ReviewStatus.Approved)
                        .Average(r => (double?)r.Rating) ?? 0
                })
                .ToListAsync();

            var sortedProducts = sortBy switch
            {
                "quantity" => products.OrderByDescending(p => p.SoldQuantity),
                "rating" => products.OrderByDescending(p => p.AverageRating),
                _ => products.OrderByDescending(p => p.Revenue)
            };

            return Ok(sortedProducts.Take(limit));
        }

        // GET: api/Analytics/CategoryPerformance
        [HttpGet("CategoryPerformance")]
        public async Task<ActionResult> GetCategoryPerformance()
        {
            var categories = await _context.Products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    ProductCount = g.Count(),
                    TotalStock = g.Sum(p => p.StockQuantity),
                    AveragePrice = g.Average(p => p.SalePrice > 0 ? p.SalePrice : p.Price),
                    OutOfStockCount = g.Count(p => p.StockQuantity == 0),
                    LowStockCount = g.Count(p => p.StockQuantity > 0 && p.StockQuantity <= p.AlertQuantity),
                    ArEnabledCount = g.Count(p => p.ArEnabled)
                })
                .OrderByDescending(c => c.ProductCount)
                .ToListAsync();

            return Ok(categories);
        }

        private int GetWeekNumber(DateTime date)
        {
            var culture = System.Globalization.CultureInfo.CurrentCulture;
            return culture.Calendar.GetWeekOfYear(date, 
                System.Globalization.CalendarWeekRule.FirstFourDayWeek, 
                DayOfWeek.Sunday);
        }
    }
}