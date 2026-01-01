using System.ComponentModel.DataAnnotations;
using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Wishlist
        [HttpGet]
        public async Task<IActionResult> GetWishlist(
            [FromQuery] int? userId = null,
            [FromQuery] string sortBy = "newest",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var query = _context.WishlistItems
                .Where(item => item.IsActive);

            // Sorting
            query = sortBy switch
            {
                "price_low" => query.OrderBy(item => item.Price),
                "price_high" => query.OrderByDescending(item => item.Price),
                "name" => query.OrderBy(item => item.ProductName),
                "popular" => query.OrderByDescending(item => item.QuantitySaved),
                "oldest" => query.OrderBy(item => item.AddedDate),
                _ => query.OrderByDescending(item => item.AddedDate) // newest
            };

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(item => new
                {
                    item.Id,
                    item.ProductId,
                    item.ProductName,
                    item.Description,
                    item.Price,
                    item.Quantity,
                    item.QuantitySaved,
                    item.ArEnabled,
                    item.ImageUrl,
                    item.Category,
                    AddedDate = item.AddedDate,
                    TimeAgo = item.GetTimeAgo(),
                    Total = item.GetTotal()
                })
                .ToListAsync();

            return Ok(new
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            });
        }

        // GET: api/Wishlist/Summary
        [HttpGet("Summary")]
        public async Task<IActionResult> GetWishlistSummary()
        {
            var items = await _context.WishlistItems
                .Where(item => item.IsActive)
                .ToListAsync();

            var summary = new
            {
                TotalItems = items.Count,
                TotalValue = items.Sum(item => item.GetTotal()),
                ArReadyItems = items.Count(item => item.ArEnabled),
                MostPopularItem = items.OrderByDescending(item => item.QuantitySaved)
                    .Select(item => new
                    {
                        item.ProductName,
                        item.QuantitySaved,
                        item.Price,
                        item.ImageUrl
                    })
                    .FirstOrDefault(),
                Categories = items.GroupBy(item => item.Category)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Count = g.Count(),
                        TotalValue = g.Sum(item => item.GetTotal())
                    })
                    .OrderByDescending(c => c.Count)
                    .ToList()
            };

            return Ok(summary);
        }

        // GET: api/Wishlist/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWishlistItem(int id)
        {
            var item = await _context.WishlistItems
                .FirstOrDefaultAsync(item => item.Id == id && item.IsActive);

            if (item == null)
                return NotFound("العنصر غير موجود في قائمة الرغبات");

            return Ok(item);
        }

        // POST: api/Wishlist
        [HttpPost]
        public async Task<IActionResult> AddToWishlist(AddToWishlistDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // التحقق من وجود المنتج
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return NotFound("المنتج غير موجود");

            // التحقق إذا كان المنتج موجود بالفعل في قائمة الرغبات
            var existingItem = await _context.WishlistItems
                .FirstOrDefaultAsync(item => item.ProductId == dto.ProductId && item.IsActive);

            if (existingItem != null)
            {
                // تحديث الكمية إذا كان موجوداً
                existingItem.Quantity += dto.Quantity;
                existingItem.UpdatedDate = DateTime.Now;
                existingItem.Notes = dto.Notes;
                
                await _context.SaveChangesAsync();
                
                return Ok(new
                {
                    message = "تم تحديث الكمية في قائمة الرغبات",
                    ItemId = existingItem.Id,
                    NewQuantity = existingItem.Quantity
                });
            }

            // إضافة عنصر جديد
            var wishlistItem = new WishlistItem
            {
                ProductId = dto.ProductId,
                ProductName = product.Name,
                Description = product.Description,
                Price = (decimal)(product.SalePrice > 0 ? product.SalePrice : product.Price),
                Quantity = dto.Quantity,
                ArEnabled = product.ArEnabled,
                ImageUrl = product.ImageUrl,
                Category = product.Category,
                AddedDate = DateTime.Now,
                Notes = dto.Notes,
                IsActive = true
            };

            _context.WishlistItems.Add(wishlistItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWishlistItem), 
                new { id = wishlistItem.Id }, 
                new
                {
                    message = "تم إضافة المنتج إلى قائمة الرغبات",
                    wishlistItem.Id,
                    wishlistItem.ProductName,
                    wishlistItem.Price,
                    wishlistItem.Quantity
                });
        }

        // PUT: api/Wishlist/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWishlistItem(int id, UpdateWishlistItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var item = await _context.WishlistItems.FindAsync(id);
            if (item == null || !item.IsActive)
                return NotFound("العنصر غير موجود في قائمة الرغبات");

            // تحديث البيانات
            if (dto.Quantity.HasValue && dto.Quantity.Value > 0)
            {
                item.Quantity = dto.Quantity.Value;
            }

            if (!string.IsNullOrEmpty(dto.Notes))
            {
                item.Notes = dto.Notes;
            }

            item.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "تم تحديث العنصر بنجاح",
                item.Id,
                item.Quantity,
                item.Notes
            });
        }

        // DELETE: api/Wishlist/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWishlist(int id)
        {
            var item = await _context.WishlistItems.FindAsync(id);
            if (item == null)
                return NotFound("العنصر غير موجود في قائمة الرغبات");

            // بدلاً من الحذف الفعلي، نقوم بتعطيل العنصر
            item.IsActive = false;
            item.UpdatedDate = DateTime.Now;
            
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إزالة المنتج من قائمة الرغبات" });
        }

        // POST: api/Wishlist/MoveToCart/5
        [HttpPost("MoveToCart/{id}")]
        public async Task<IActionResult> MoveToCart(int id)
        {
            var wishlistItem = await _context.WishlistItems.FindAsync(id);
            if (wishlistItem == null || !wishlistItem.IsActive)
                return NotFound("العنصر غير موجود في قائمة الرغبات");

            // الحصول على العربة
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync();

            if (cart == null)
            {
                cart = new ShoppingCart { Items = new List<CartItem>() };
                _context.ShoppingCarts.Add(cart);
            }

            // البحث عن المنتج في المخزون
            var product = await _context.Products.FindAsync(wishlistItem.ProductId);
            if (product == null)
            {
                return BadRequest("المنتج غير متوفر حالياً");
            }

            // التحقق من توفر الكمية
            if (product.StockQuantity < wishlistItem.Quantity)
            {
                return BadRequest($"الكمية المطلوبة غير متوفرة. المتوفر: {product.StockQuantity}");
            }

            // إضافة إلى العربة
            var existingCartItem = cart.Items.FirstOrDefault(i => i.ProductId == wishlistItem.ProductId);
            
            if (existingCartItem != null)
            {
                existingCartItem.Quantity += wishlistItem.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = wishlistItem.ProductId,
                    ProductName = wishlistItem.ProductName,
                    UnitPrice = wishlistItem.Price,
                    Quantity = wishlistItem.Quantity,
                    ImageUrl = wishlistItem.ImageUrl,
                    ShoppingCartId = cart.Id
                };
                cart.Items.Add(cartItem);
            }

            // إزالة من قائمة الرغبات
            wishlistItem.IsActive = false;
            wishlistItem.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "تم نقل المنتج إلى عربة التسوق",
                CartItemsCount = cart.Items.Count,
                WishlistItemsCount = await _context.WishlistItems.CountAsync(item => item.IsActive)
            });
        }

        // POST: api/Wishlist/Clear
        [HttpPost("Clear")]
        public async Task<IActionResult> ClearWishlist()
        {
            var items = await _context.WishlistItems
                .Where(item => item.IsActive)
                .ToListAsync();

            if (!items.Any())
                return Ok(new { message = "قائمة الرغبات فارغة بالفعل" });

            foreach (var item in items)
            {
                item.IsActive = false;
                item.UpdatedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Ok(new 
            { 
                message = $"تم مسح {items.Count} عنصر من قائمة الرغبات",
                ClearedCount = items.Count 
            });
        }

        // GET: api/Wishlist/Suggestions
        [HttpGet("Suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] int limit = 5)
        {
            // الحصول على الفئات الأكثر شيوعاً في قائمة الرغبات
            var popularCategories = await _context.WishlistItems
                .Where(item => item.IsActive)
                .GroupBy(item => item.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .Take(3)
                .Select(g => g.Category)
                .ToListAsync();

            var suggestions = await _context.Products
                .Where(product => 
                    product.IsVisible && 
                    product.StockQuantity > 0 &&
                    popularCategories.Contains(product.Category))
                .OrderByDescending(product => product.IsFeatured ? 1 : 0)
                .ThenByDescending(product => product.Price)
                .Take(limit)
                .Select(product => new
                {
                    product.Id,
                    product.Name,
                    product.Price,
                    product.SalePrice,
                    product.ImageUrl,
                    product.Category,
                    product.ArEnabled
                })
                .ToListAsync();

            return Ok(suggestions);
        }

        // GET: api/Wishlist/Compare
        [HttpGet("Compare")]
        public async Task<IActionResult> CompareItems([FromQuery] int[] itemIds)
        {
            if (itemIds == null || itemIds.Length < 2)
                return BadRequest("يجب تحديد عنصرين على الأقل للمقارنة");

            var items = await _context.WishlistItems
                .Where(item => itemIds.Contains(item.Id) && item.IsActive)
                .ToListAsync();

            if (items.Count < 2)
                return NotFound("لم يتم العثور على العناصر المطلوبة");

            var comparison = items.Select(item => new
            {
                item.Id,
                item.ProductName,
                item.Price,
                item.Description,
                item.ArEnabled,
                item.ImageUrl,
                item.Category,
                Total = item.GetTotal(),
                TimeAdded = item.GetTimeAgo()
            }).ToList();

            return Ok(new
            {
                Items = comparison,
                Cheapest = comparison.OrderBy(i => i.Price).First(),
                MostExpensive = comparison.OrderByDescending(i => i.Price).First(),
                AveragePrice = comparison.Average(i => i.Price)
            });
        }
    }

    // DTOs
    public class AddToWishlistDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Range(1, 10)]
        public int Quantity { get; set; } = 1;
        
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateWishlistItemDto
    {
        [Range(1, 10)]
        public int? Quantity { get; set; }
        
        public string Notes { get; set; } = string.Empty;
    }
}