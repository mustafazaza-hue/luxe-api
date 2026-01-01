using Luxe.Api.Data;
using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CheckoutController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Checkout/Process
        [HttpPost("Process")]
        public async Task<IActionResult> ProcessCheckout(CheckoutRequest request)
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();
            
            if (cart == null || !cart.Items.Any())
                return BadRequest("العربة فارغة");
            
            // التحقق من توفر المنتجات
            foreach (var item in cart.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                    return BadRequest($"المنتج {item.ProductName} غير متوفر");
            }
            
            // إنشاء الطلب
            var order = new Order
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                CustomerPhone = request.CustomerPhone,
                ShippingAddress = request.ShippingAddress,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.Now,
                Items = new List<OrderItem>()
            };
            
            decimal subtotal = 0;
            foreach (var cartItem in cart.Items)
            {
                var product = await _context.Products.FindAsync(cartItem.ProductId);
                
                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = cartItem.UnitPrice,
                    Quantity = cartItem.Quantity
                };
                
                order.Items.Add(orderItem);
                subtotal += orderItem.UnitPrice * orderItem.Quantity;
                
                // تحديث المخزون
                product.StockQuantity -= cartItem.Quantity;
            }
            
            order.Subtotal = subtotal;
            order.Tax = subtotal * 0.07m;
            order.Shipping = CalculateShipping(subtotal);
            order.TotalAmount = order.Subtotal + order.Tax + order.Shipping;
            
            // حفظ الطلب
            _context.Orders.Add(order);
            
            // تفريغ العربة
            cart.Items.Clear();
            
            await _context.SaveChangesAsync();
            
            return Ok(new
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                Message = "تم إنشاء الطلب بنجاح",
                TotalAmount = order.TotalAmount
            });
        }

        private decimal CalculateShipping(decimal subtotal)
        {
            return subtotal >= 1000 ? 0 : 12.99m;
        }
    }

    public class CheckoutRequest
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
    }
}