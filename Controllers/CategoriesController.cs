using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CategoriesController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ImageUrl,
                    ProductCount = _context.Products.Count(p => p.Category == c.Name)
                })
                .ToListAsync();
            
            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _context.Categories
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ImageUrl
                })
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (category == null) 
                return NotFound(new { message = "الفئة غير موجودة" });
            
            var products = await _context.Products
                .Where(p => p.Category == category.Name)
                .Take(10)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.ImageUrl,
                    p.Description
                })
                .ToListAsync();
            
            return Ok(new
            {
                category,
                Products = products,
                ProductCount = products.Count
            });
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            // التحقق من البيانات الأساسية
            if (string.IsNullOrEmpty(category.Name))
                return BadRequest(new { message = "اسم الفئة مطلوب" });
            
            // التحقق من عدم تكرار الاسم
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.ToLower() == category.Name.ToLower());
            
            if (existingCategory != null)
                return Conflict(new { message = "اسم الفئة موجود بالفعل" });
            
            // تعيين قيم افتراضية إذا كانت فارغة
            if (string.IsNullOrEmpty(category.ImageUrl))
                category.ImageUrl = "/images/categories/default.jpg";
            
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, new
            {
                category.Id,
                category.Name,
                category.Description,
                category.ImageUrl
            });
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category)
        {
            if (id != category.Id) 
                return BadRequest();
            
            // التحقق من وجود الفئة
            var existingCategory = await _context.Categories.FindAsync(id);
            if (existingCategory == null) 
                return NotFound(new { message = "الفئة غير موجودة" });
            
            // التحقق من عدم تكرار الاسم إذا تم تغييره
            if (existingCategory.Name != category.Name)
            {
                var duplicateCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name.ToLower() == category.Name.ToLower() && c.Id != id);
                
                if (duplicateCategory != null)
                    return Conflict(new { message = "اسم الفئة موجود بالفعل" });
            }
            
            // تحديث البيانات
            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.ImageUrl = string.IsNullOrEmpty(category.ImageUrl) 
                ? existingCategory.ImageUrl 
                : category.ImageUrl;
            
            _context.Entry(existingCategory).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return Ok(new
            {
                message = "تم تحديث الفئة بنجاح",
                category = new
                {
                    existingCategory.Id,
                    existingCategory.Name,
                    existingCategory.Description,
                    existingCategory.ImageUrl
                }
            });
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) 
                return NotFound(new { message = "الفئة غير موجودة" });
            
            // التحقق من وجود منتجات مرتبطة بالفئة
            var hasProducts = await _context.Products
                .AnyAsync(p => p.Category == category.Name);
            
            if (hasProducts)
                return BadRequest(new { 
                    message = "لا يمكن حذف الفئة لأنها تحتوي على منتجات",
                    suggestion = "يمكنك تغيير منتجات هذه الفئة أولاً أو تعطيل الفئة بدلاً من حذفها"
                });
            
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم حذف الفئة بنجاح" });
        }

        // POST: api/Categories/{id}/upload-image
        [HttpPost("{id}/upload-image")]
        public async Task<IActionResult> UploadCategoryImage(int id, IFormFile file)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(new { message = "الفئة غير موجودة" });
            
            // التحقق من الملف
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "يرجى اختيار صورة" });
            
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            
            if (!allowedExtensions.Contains(fileExtension))
                return BadRequest(new { 
                    message = "نوع الملف غير مدعوم",
                    supportedTypes = allowedExtensions 
                });
            
            // إنشاء مجلد الصور إذا لم يكن موجوداً
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "categories");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            
            // إنشاء اسم فريد للملف
            var fileName = $"category_{id}_{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, fileName);
            
            // حفظ الملف
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            // تحديث مسار الصورة
            category.ImageUrl = $"/images/categories/{fileName}";
            await _context.SaveChangesAsync();
            
            return Ok(new
            {
                message = "تم رفع الصورة بنجاح",
                imageUrl = category.ImageUrl
            });
        }

        // GET: api/Categories/simple (للقوائم المختصرة)
        [HttpGet("simple")]
        public async Task<IActionResult> GetSimpleCategories()
        {
            var categories = await _context.Categories
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.ImageUrl,
                    ProductCount = _context.Products.Count(p => p.Category == c.Name)
                })
                .ToListAsync();
            
            return Ok(categories);
        }
    }
}