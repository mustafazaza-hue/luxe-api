using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();
            
            if (cart == null)
            {
                cart = new ShoppingCart { Items = new List<CartItem>() };
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();
            }
            
            return Ok(cart);
        }

        // POST: api/Cart/AddItem
        [HttpPost("AddItem")]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null) return NotFound("المنتج غير موجود");
            
            if (product.StockQuantity < dto.Quantity)
                return BadRequest("الكمية غير متوفرة");
            
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();
            
            if (cart == null)
            {
                cart = new ShoppingCart { Items = new List<CartItem>() };
                _context.ShoppingCarts.Add(cart);
            }
            
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = (decimal)(product.SalePrice > 0 ? product.SalePrice : product.Price),
                    Quantity = dto.Quantity,
                    ImageUrl = product.ImageUrl
                };
                cart.Items.Add(cartItem);
            }
            
            await _context.SaveChangesAsync();
            return Ok(new { message = "تم الإضافة بنجاح" });
        }

        // DELETE: api/Cart/RemoveItem/{itemId}
        [HttpDelete("RemoveItem/{itemId}")]
        public async Task<IActionResult> RemoveCartItem(int itemId)
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();
            
            if (cart == null) return NotFound("العربة غير موجودة");
            
            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return NotFound("العنصر غير موجود");
            
            cart.Items.Remove(item);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }

        // POST: api/Cart/Clear
        [HttpPost("Clear")]
        public async Task<IActionResult> ClearCart()
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();
            
            if (cart == null) return NotFound("العربة غير موجودة");
            
            cart.Items.Clear();
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم التفريغ بنجاح" });
        }
    }

    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}