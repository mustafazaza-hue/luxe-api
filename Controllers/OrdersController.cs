using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Microsoft.AspNetCore.Mvc;
using Luxe.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(
            [FromQuery] string status = "",
            [FromQuery] string search = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.Orders
                    .Include(o => o.Items)
                    .AsQueryable();

                // فلترة حسب الحالة
                if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
                {
                    query = query.Where(o => o.Status == orderStatus);
                }

                // بحث
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(o => 
                        o.CustomerName.Contains(search) ||
                        o.CustomerEmail.Contains(search) ||
                        o.Id.ToString().Contains(search));
                }

                var totalCount = await query.CountAsync();
                var orders = await query
                    .OrderByDescending(o => o.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new
                    {
                        o.Id,
                        o.CustomerName,
                        o.CustomerEmail,
                        o.Status,
                        o.TotalAmount,
                        o.CreatedAt,
                        ItemsCount = o.Items.Count,
                        Items = o.Items.Select(i => new
                        {
                            i.ProductName,
                            i.UnitPrice,
                            i.Quantity
                        })
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    Orders = orders
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب الطلبات: {ex.Message}");
            }
        }

        // GET: api/Orders/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return NotFound($"الطلب رقم {id} غير موجود");
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب الطلب: {ex.Message}");
            }
        }

        // POST: api/Orders/Create
        [HttpPost("Create")]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                // التحقق من صحة بيانات الطلب
                if (request.Items == null || !request.Items.Any())
                {
                    return BadRequest("الطلب يجب أن يحتوي على منتجات على الأقل");
                }

                // التحقق من توفر المنتجات
                var outOfStockProducts = new List<string>();
                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        outOfStockProducts.Add($"المنتج غير موجود: {item.ProductId}");
                    }
                    else if (product.StockQuantity < item.Quantity)
                    {
                        outOfStockProducts.Add($"{product.Name}: المتوفر {product.StockQuantity}, المطلوب {item.Quantity}");
                    }
                }

                if (outOfStockProducts.Any())
                {
                    return BadRequest(new
                    {
                        Message = "بعض المنتجات غير متوفرة بالكمية المطلوبة",
                        OutOfStockProducts = outOfStockProducts
                    });
                }

                // إنشاء الطلب
#pragma warning disable CS8601 // Possible null reference assignment.
                var order = new Order
                {
                    CustomerName = request.CustomerName,
                    CustomerEmail = request.CustomerEmail,
                    CustomerPhone = request.CustomerPhone,
                    ShippingAddress = request.ShippingAddress,
                    BillingAddress = request.BillingAddress,
                    Status = OrderStatus.Pending,
                    PaymentMethod = request.PaymentMethod,
                    Notes = request.Notes,
                    Items = new List<OrderItem>(),
                    CreatedAt = DateTime.Now
                };
                // حساب المجاميع
                decimal subtotal = 0;
                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null) continue;

                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        UnitPrice = (decimal)(product.SalePrice > 0 ? product.SalePrice : product.Price),
                        Quantity = item.Quantity
                    };

                    order.Items.Add(orderItem);
                    subtotal += orderItem.UnitPrice * orderItem.Quantity;

                    // تحديث مخزون المنتج
                    product.StockQuantity -= item.Quantity;
                }

                // حساب الضريبة والشحن
                decimal tax = subtotal * 0.07m; // 7% ضريبة
                decimal shipping = subtotal >= 1000 ? 0 : 12.99m;

                order.Subtotal = subtotal;
                order.Tax = tax;
                order.Shipping = shipping;
                order.TotalAmount = subtotal + tax + shipping;

                // حفظ الطلب
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new
                {
                    OrderId = order.Id,
                    Message = "تم إنشاء الطلب بنجاح",
                    TotalAmount = order.TotalAmount,
                    Status = order.Status.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في إنشاء الطلب: {ex.Message}");
            }
        }

        // PUT: api/Orders/{id}/Status
        [HttpPut("{id}/Status")]
        public async Task<ActionResult<Order>> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    return NotFound($"الطلب رقم {id} غير موجود");
                }

                if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
                {
                    return BadRequest("حالة الطلب غير صالحة");
                }

                // حفظ الحالة السابقة
                var oldStatus = order.Status;
                order.Status = newStatus;

                // إضافة سجل للتغيير
                order.StatusHistory ??= new List<StatusHistory>();
                order.StatusHistory.Add(new StatusHistory
                {
                    Status = newStatus,
                    ChangedAt = DateTime.Now,
                    Notes = request.Notes
                });

                // إذا تم الإلغاء، إرجاع المنتجات للمخزون
                if (newStatus == OrderStatus.Cancelled && oldStatus != OrderStatus.Cancelled)
                {
                    var orderItems = await _context.OrderItems
                        .Where(i => i.OrderId == id)
                        .ToListAsync();

                    foreach (var item in orderItems)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += item.Quantity;
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    OrderId = order.Id,
                    OldStatus = oldStatus.ToString(),
                    NewStatus = newStatus.ToString(),
                    Message = "تم تحديث حالة الطلب بنجاح"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في تحديث حالة الطلب: {ex.Message}");
            }
        }

        // PUT: api/Orders/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Order>> UpdateOrder(int id, [FromBody] UpdateOrderRequest request)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return NotFound($"الطلب رقم {id} غير موجود");
                }

                // تحديث بيانات العميل
                if (!string.IsNullOrEmpty(request.CustomerName))
                    order.CustomerName = request.CustomerName;
                
                if (!string.IsNullOrEmpty(request.CustomerEmail))
                    order.CustomerEmail = request.CustomerEmail;
                
                if (!string.IsNullOrEmpty(request.CustomerPhone))
                    order.CustomerPhone = request.CustomerPhone;
                
                if (!string.IsNullOrEmpty(request.ShippingAddress))
                    order.ShippingAddress = request.ShippingAddress;
                
                if (!string.IsNullOrEmpty(request.Notes))
                    order.Notes = request.Notes;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    OrderId = order.Id,
                    Message = "تم تحديث بيانات الطلب بنجاح"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في تحديث الطلب: {ex.Message}");
            }
        }

        // DELETE: api/Orders/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return NotFound($"الطلب رقم {id} غير موجود");
                }

                // لا يمكن حذف الطلبات المكتملة أو المشحونة
                if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Shipped)
                {
                    return BadRequest("لا يمكن حذف الطلبات المكتملة أو المشحونة");
                }

                // إرجاع المنتجات للمخزون إذا لم تكن ملغاة
                if (order.Status != OrderStatus.Cancelled)
                {
                    foreach (var item in order.Items)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += item.Quantity;
                        }
                    }
                }

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"تم حذف الطلب رقم {id} بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في حذف الطلب: {ex.Message}");
            }
        }

        // GET: api/Orders/Stats
        [HttpGet("Stats")]
        public async Task<ActionResult<OrderStats>> GetOrderStats()
        {
            try
            {
                var today = DateTime.Now.Date;
                var weekAgo = today.AddDays(-7);
                var monthAgo = today.AddDays(-30);

                var stats = new OrderStats
                {
                    TotalOrders = await _context.Orders.CountAsync(),
                    TotalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                    PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
                    ProcessingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Processing),
                    ShippedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Shipped),
                    CompletedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed),
                    CancelledOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled),
                    
                    TodayOrders = await _context.Orders.CountAsync(o => o.CreatedAt.Date == today),
                    TodayRevenue = await _context.Orders
                        .Where(o => o.CreatedAt.Date == today)
                        .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                    
                    WeeklyOrders = await _context.Orders.CountAsync(o => o.CreatedAt >= weekAgo),
                    WeeklyRevenue = await _context.Orders
                        .Where(o => o.CreatedAt >= weekAgo)
                        .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                    
                    MonthlyOrders = await _context.Orders.CountAsync(o => o.CreatedAt >= monthAgo),
                    MonthlyRevenue = await _context.Orders
                        .Where(o => o.CreatedAt >= monthAgo)
                        .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                    
                    AverageOrderValue = await _context.Orders
                        .Where(o => o.TotalAmount > 0)
                        .AverageAsync(o => (decimal?)o.TotalAmount) ?? 0
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب إحصائيات الطلبات: {ex.Message}");
            }
        }

        // GET: api/Orders/DashboardStats
        [HttpGet("DashboardStats")]
        public async Task<ActionResult<DashboardOrderStats>> GetDashboardOrderStats()
        {
            try
            {
                var today = DateTime.Now.Date;
                var yesterday = today.AddDays(-1);
                var lastWeek = today.AddDays(-7);
                var lastMonth = today.AddMonths(-1);

                var totalOrders = await _context.Orders.CountAsync();
                var totalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
                
                var todayOrders = await _context.Orders.CountAsync(o => o.CreatedAt.Date == today);
                var todayRevenue = await _context.Orders
                    .Where(o => o.CreatedAt.Date == today)
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
                
                var yesterdayOrders = await _context.Orders.CountAsync(o => o.CreatedAt.Date == yesterday);
                var yesterdayRevenue = await _context.Orders
                    .Where(o => o.CreatedAt.Date == yesterday)
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

                var stats = new DashboardOrderStats
                {
                    TotalOrders = totalOrders,
                    TotalRevenue = totalRevenue,
                    TodayOrders = todayOrders,
                    TodayRevenue = todayRevenue,
                    YesterdayOrders = yesterdayOrders,
                    YesterdayRevenue = yesterdayRevenue,
                    
                    PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
                    ProcessingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Processing),
                    ShippedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Shipped),
                    CompletedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed),
                    CancelledOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled),
                    
                    AverageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0,
                    
                    // حساب النمو
                    OrdersGrowth = yesterdayOrders > 0 
                        ? ((todayOrders - yesterdayOrders) * 100m) / yesterdayOrders 
                        : (todayOrders > 0 ? 100 : 0),
                    
                    RevenueGrowth = yesterdayRevenue > 0 
                        ? ((todayRevenue - yesterdayRevenue) * 100m) / yesterdayRevenue 
                        : (todayRevenue > 0 ? 100 : 0)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب إحصائيات لوحة التحكم: {ex.Message}");
            }
        }

        // GET: api/Orders/Recent
        [HttpGet("Recent")]
        public async Task<ActionResult<IEnumerable<object>>> GetRecentOrders([FromQuery] int count = 10)
        {
            try
            {
                var recentOrders = await _context.Orders
                    .Include(o => o.Items)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(count)
                    .Select(o => new
                    {
                        o.Id,
                        o.CustomerName,
                        o.Status,
                        o.TotalAmount,
                        o.CreatedAt,
                        ItemsCount = o.Items.Count,
                        LastItem = o.Items.OrderByDescending(i => i.Id).FirstOrDefault()
                    })
                    .ToListAsync();

                return Ok(recentOrders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في جلب الطلبات الأخيرة: {ex.Message}");
            }
        }

        // POST: api/Orders/BulkStatusUpdate
        [HttpPost("BulkStatusUpdate")]
        public async Task<ActionResult> BulkUpdateOrderStatus([FromBody] BulkStatusUpdateRequest request)
        {
            try
            {
                if (request.OrderIds == null || !request.OrderIds.Any())
                {
                    return BadRequest("يجب تحديد طلبات لتحديث حالتها");
                }

                if (!Enum.TryParse<OrderStatus>(request.NewStatus, true, out var newStatus))
                {
                    return BadRequest("حالة الطلب غير صالحة");
                }

                var orders = await _context.Orders
                    .Where(o => request.OrderIds.Contains(o.Id))
                    .ToListAsync();

                if (!orders.Any())
                {
                    return NotFound("لم يتم العثور على الطلبات المحددة");
                }

                foreach (var order in orders)
                {
                    var oldStatus = order.Status;
                    order.Status = newStatus;

                    // إضافة سجل للتغيير
                    order.StatusHistory ??= new List<StatusHistory>();
                    order.StatusHistory.Add(new StatusHistory
                    {
                        Status = newStatus,
                        ChangedAt = DateTime.Now,
                        Notes = request.Reason
                    });

                    // إذا تم الإلغاء، إرجاع المنتجات للمخزون
                    if (newStatus == OrderStatus.Cancelled && oldStatus != OrderStatus.Cancelled)
                    {
                        var orderItems = await _context.OrderItems
                            .Where(i => i.OrderId == order.Id)
                            .ToListAsync();

                        foreach (var item in orderItems)
                        {
                            var product = await _context.Products.FindAsync(item.ProductId);
                            if (product != null)
                            {
                                product.StockQuantity += item.Quantity;
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = $"تم تحديث حالة {orders.Count} طلب بنجاح",
                    UpdatedOrders = orders.Count,
                    NewStatus = newStatus.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في تحديث حالة الطلبات: {ex.Message}");
            }
        }
    }

    // فئات الطلبات (DTOs)
    public class CreateOrderRequest
    {
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string? ShippingAddress { get; set; }
        public string? BillingAddress { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
        public List<OrderItemRequest>? Items { get; set; }
    }

    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateStatusRequest
    {
        public string? Status { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateOrderRequest
    {
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Notes { get; set; }
    }

    public class BulkStatusUpdateRequest
    {
        public List<int>? OrderIds { get; set; }
        public string? NewStatus { get; set; }
        public string? Reason { get; set; }
    }

    // فئات الإحصائيات
    public class OrderStats
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int WeeklyOrders { get; set; }
        public decimal WeeklyRevenue { get; set; }
        public int MonthlyOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class DashboardOrderStats
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int YesterdayOrders { get; set; }
        public decimal YesterdayRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal OrdersGrowth { get; set; }
        public decimal RevenueGrowth { get; set; }
    }
}