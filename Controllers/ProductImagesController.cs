// using Luxe.Api.Data;
// using Luxe.Api.Entities;
// using Luxe.Api.Services;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace Luxe.Api.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ProductImagesController : ControllerBase
//     {
//         private readonly AppDbContext _context;
//         private readonly IImageService _imageService;

//         public ProductImagesController(AppDbContext context, IImageService imageService)
//         {
//             _context = context;
//             _imageService = imageService;
//         }

//         // GET: api/ProductImages/Product/5
//         [HttpGet("Product/{productId}")]
//         public async Task<IActionResult> GetProductImages(int productId)
//         {
//             var images = await _context.ProductImages
//                 .Where(pi => pi.ProductId == productId)
//                 .OrderBy(pi => pi.DisplayOrder)
//                 .ThenBy(pi => pi.Id)
//                 .Select(pi => new
//                 {
//                     pi.Id,
//                     pi.ImageUrl,
//                     pi.FileName,
//                     pi.FileSize,
//                     pi.DisplayOrder,
//                     pi.IsPrimary,
//                     pi.UploadedAt,
//                     FullUrl = $"{Request.Scheme}://{Request.Host}{pi.ImageUrl}" // ⬅️ رابط كامل تلقائي
//                 })
//                 .ToListAsync();

//             return Ok(images);
//         }

//         // POST: api/ProductImages/Upload
//         [HttpPost("Upload")]
//         public async Task<IActionResult> UploadProductImage([FromForm] UploadProductImageDto dto)
//         {
//             if (!ModelState.IsValid)
//                 return BadRequest(ModelState);

//             try
//             {
//                 // حفظ الصورة (مسار تلقائي)
//                 var imageUrl = await _imageService.SaveProductImageAsync(dto.File, dto.ProductId);

//                 // حفظ في قاعدة البيانات
//                 var productImage = new ProductImage
//                 {
//                     ProductId = dto.ProductId,
//                     ImageUrl = imageUrl,
//                     FileName = dto.File.FileName,
//                     FileSize = dto.File.Length,
//                     DisplayOrder = dto.DisplayOrder ?? 0,
//                     IsPrimary = dto.IsPrimary ?? false,
//                     UploadedAt = DateTime.UtcNow
//                 };

//                 _context.ProductImages.Add(productImage);
//                 await _context.SaveChangesAsync();

//                 // إذا كانت الصورة أساسية، تحديث بقية الصور
//                 if (productImage.IsPrimary)
//                 {
//                     await UpdatePrimaryImage(productImage.ProductId, productImage.Id);
//                 }

//                 return Ok(new
//                 {
//                     success = true,
//                     message = "Image uploaded successfully",
//                     image = new
//                     {
//                         productImage.Id,
//                         productImage.ImageUrl,
//                         FullUrl = $"{Request.Scheme}://{Request.Host}{productImage.ImageUrl}",
//                         productImage.IsPrimary,
//                         productImage.DisplayOrder
//                     }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, message = ex.Message });
//             }
//         }

//         // POST: api/ProductImages/UploadMultiple
//         [HttpPost("UploadMultiple")]
//         public async Task<IActionResult> UploadMultipleProductImages([FromForm] UploadMultipleImagesDto dto)
//         {
//             if (dto.Files == null || dto.Files.Count == 0)
//                 return BadRequest("No files uploaded");

//             var results = new List<object>();
//             var productId = dto.ProductId;

//             foreach (var file in dto.Files)
//             {
//                 try
//                 {
//                     var imageUrl = await _imageService.SaveProductImageAsync(file, productId);

//                     var productImage = new ProductImage
//                     {
//                         ProductId = productId,
//                         ImageUrl = imageUrl,
//                         FileName = file.FileName,
//                         FileSize = file.Length,
//                         DisplayOrder = 0,
//                         IsPrimary = false,
//                         UploadedAt = DateTime.UtcNow
//                     };

//                     _context.ProductImages.Add(productImage);
//                     results.Add(new
//                     {
//                         fileName = file.FileName,
//                         success = true,
//                         imageUrl,
//                         fullUrl = $"{Request.Scheme}://{Request.Host}{imageUrl}"
//                     });
//                 }
//                 catch (Exception ex)
//                 {
//                     results.Add(new
//                     {
//                         fileName = file.FileName,
//                         success = false,
//                         error = ex.Message
//                     });
//                 }
//             }

//             await _context.SaveChangesAsync();

//             // جعل أول صورة أساسية إذا لم تكن هناك صور أساسية
//             var hasPrimary = await _context.ProductImages
//                 .AnyAsync(pi => pi.ProductId == productId && pi.IsPrimary);
            
//             if (!hasPrimary && results.Any(r => (bool)r.GetType().GetProperty("success").GetValue(r)))
//             {
//                 var firstImage = await _context.ProductImages
//                     .FirstOrDefaultAsync(pi => pi.ProductId == productId);
                
//                 if (firstImage != null)
//                 {
//                     firstImage.IsPrimary = true;
//                     await _context.SaveChangesAsync();
//                 }
//             }

//             return Ok(new { success = true, results });
//         }

//         // PUT: api/ProductImages/5/SetPrimary
//         [HttpPut("{id}/SetPrimary")]
//         public async Task<IActionResult> SetPrimaryImage(int id)
//         {
//             var image = await _context.ProductImages.FindAsync(id);
//             if (image == null)
//                 return NotFound("Image not found");

//             await UpdatePrimaryImage(image.ProductId, id);
            
//             return Ok(new 
//             { 
//                 success = true, 
//                 message = "Image set as primary",
//                 imageId = id 
//             });
//         }

//         // PUT: api/ProductImages/5/Order
//         [HttpPut("{id}/Order")] 
//         public async Task<IActionResult> UpdateImageOrder(int id, [FromBody] UpdateImageOrderDto dto)
//         {
//             var image = await _context.ProductImages.FindAsync(id);
//             if (image == null)
//                 return NotFound("Image not found");

//             image.DisplayOrder = dto.Order;
//             await _context.SaveChangesAsync();

//             return Ok(new 
//             { 
//                 success = true, 
//                 message = "Image order updated",
//                 imageId = id,
//                 newOrder = dto.Order 
//             });
//         }

//         // DELETE: api/ProductImages/5
//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteProductImage(int id)
//         {
//             var image = await _context.ProductImages.FindAsync(id);
//             if (image == null)
//                 return NotFound("Image not found");

//             try
//             {
//                 // حذف الملف من السيرفر
//                 var deleted = await _imageService.DeleteImageAsync(image.ImageUrl);
                
//                 // حذف من قاعدة البيانات
//                 _context.ProductImages.Remove(image);
//                 await _context.SaveChangesAsync();

//                 // إذا كانت الصورة المحذوفة أساسية، اجعل صورة أخرى أساسية
//                 if (image.IsPrimary)
//                 {
//                     var nextImage = await _context.ProductImages
//                         .FirstOrDefaultAsync(pi => pi.ProductId == image.ProductId);
                    
//                     if (nextImage != null)
//                     {
//                         nextImage.IsPrimary = true;
//                         await _context.SaveChangesAsync();
//                     }
//                 }

//                 return Ok(new 
//                 { 
//                     success = true, 
//                     message = "Image deleted successfully",
//                     fileDeleted = deleted 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, message = ex.Message });
//             }
//         }

//         // GET: api/ProductImages/AllowedTypes
//         [HttpGet("AllowedTypes")]
//         public IActionResult GetAllowedTypes()
//         {
//             return Ok(new
//             {
//                 extensions = _imageService.GetAllowedExtensions(),
//                 maxSize = _imageService.GetMaxFileSize(),
//                 maxSizeMB = _imageService.GetMaxFileSize() / (1024 * 1024)
//             });
//         }

//         private async Task UpdatePrimaryImage(int productId, int primaryImageId)
//         {
//             // إلغاء أساسية كل الصور للمنتج
//             var productImages = await _context.ProductImages
//                 .Where(pi => pi.ProductId == productId)
//                 .ToListAsync();

//             foreach (var img in productImages)
//             {
//                 img.IsPrimary = (img.Id == primaryImageId);
//             }

//             await _context.SaveChangesAsync();
//         }
//     }

//     // DTOs
//     public class UploadProductImageDto
//     {
//         public int ProductId { get; set; }
//         public IFormFile File { get; set; }
//         public int? DisplayOrder { get; set; }
//         public bool? IsPrimary { get; set; }
//     }

//     public class UploadMultipleImagesDto
//     {
//         public int ProductId { get; set; }
//         public List<IFormFile> Files { get; set; }
//     }

//     public class UpdateImageOrderDto
//     {
//         public int Order { get; set; }
//     }
// }