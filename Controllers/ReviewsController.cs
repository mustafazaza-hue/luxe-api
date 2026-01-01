using Luxe.Api.Data;
using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Reviews
        [HttpGet]
        public async Task<IActionResult> GetReviews(
            [FromQuery] string status = "",
            [FromQuery] string productName = "",
            [FromQuery] int? rating = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.Reviews.AsQueryable();

                // فلترة حسب الحالة
                if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReviewStatus>(status, true, out var reviewStatus))
                {
                    query = query.Where(r => r.Status == reviewStatus);
                }

                // فلترة حسب المنتج
                if (!string.IsNullOrEmpty(productName))
                {
                    query = query.Where(r => r.ProductName.Contains(productName));
                }

                // فلترة حسب التقييم
                if (rating.HasValue && rating.Value >= 1 && rating.Value <= 5)
                {
                    query = query.Where(r => r.Rating == rating.Value);
                }

                // الحصول على العدد الإجمالي
                var totalCount = await query.CountAsync();

                // التقسيم إلى صفحات
                var reviews = await query
                    .OrderByDescending(r => r.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(r => new
                    {
                        r.Id,
                        r.CustomerName,
                        r.ProductName,
                        r.Comment,
                        r.Rating,
                        r.Status,
                        r.IsVerifiedPurchase,
                        r.CreatedAt,
                        r.HelpfulCount
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    Reviews = reviews
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // GET: api/Reviews/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReview(int id)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                
                if (review == null)
                    return NotFound("التقييم غير موجود");
                
                return Ok(review);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // GET: api/Reviews/Product/{productName}
        [HttpGet("Product/{productName}")]
        public async Task<IActionResult> GetProductReviews(string productName)
        {
            try
            {
                var reviews = await _context.Reviews
                    .Where(r => r.ProductName == productName && r.Status == ReviewStatus.Approved)
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new
                    {
                        r.Id,
                        r.CustomerName,
                        r.Rating,
                        r.Comment,
                        r.CreatedAt,
                        r.IsVerifiedPurchase,
                        r.HelpfulCount
                    })
                    .ToListAsync();

                // حساب الإحصائيات
                var stats = new
                {
                    TotalReviews = reviews.Count,
                    AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                    VerifiedReviews = reviews.Count(r => r.IsVerifiedPurchase)
                };

                return Ok(new
                {
                    Reviews = reviews,
                    Stats = stats
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // POST: api/Reviews
        [HttpPost]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request)
        {
            try
            {
                // التحقق من البيانات
                if (request == null)
                    return BadRequest("البيانات غير صحيحة");

                if (string.IsNullOrEmpty(request.CustomerName))
                    return BadRequest("اسم العميل مطلوب");

                if (string.IsNullOrEmpty(request.ProductName))
                    return BadRequest("اسم المنتج مطلوب");

                if (string.IsNullOrEmpty(request.Comment))
                    return BadRequest("نص التقييم مطلوب");

                if (request.Rating < 1 || request.Rating > 5)
                    return BadRequest("التقييم يجب أن يكون بين 1 و 5");

                // إنشاء التقييم
                var review = new Review
                {
                    CustomerName = request.CustomerName,
                    ProductName = request.ProductName,
                    Comment = request.Comment,
                    Rating = request.Rating,
                    Status = ReviewStatus.Pending,
                    IsVerifiedPurchase = request.IsVerifiedPurchase,
                    CreatedAt = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "تم إضافة التقييم بنجاح",
                    ReviewId = review.Id,
                    Status = review.Status
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // PUT: api/Reviews/{id}/Approve
        [HttpPut("{id}/Approve")]
        public async Task<IActionResult> ApproveReview(int id)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                
                if (review == null)
                    return NotFound("التقييم غير موجود");

                review.Status = ReviewStatus.Approved;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "تمت الموافقة على التقييم",
                    ReviewId = review.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // PUT: api/Reviews/{id}/Reject
        [HttpPut("{id}/Reject")]
        public async Task<IActionResult> RejectReview(int id, [FromBody] string reason = null)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                
                if (review == null)
                    return NotFound("التقييم غير موجود");

                review.Status = ReviewStatus.Rejected;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "تم رفض التقييم",
                    ReviewId = review.Id,
                    Reason = reason
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // POST: api/Reviews/{id}/Helpful
        [HttpPost("{id}/Helpful")]
        public async Task<IActionResult> MarkAsHelpful(int id)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                
                if (review == null)
                    return NotFound("التقييم غير موجود");

                // فقط التقييمات المعتمدة يمكن تقييمها
                if (review.Status != ReviewStatus.Approved)
                    return BadRequest("يمكن تقييم التقييمات المعتمدة فقط");

                review.HelpfulCount++;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "تم تسجيل التقييم كمفيد",
                    ReviewId = review.Id,
                    HelpfulCount = review.HelpfulCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // DELETE: api/Reviews/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                
                if (review == null)
                    return NotFound("التقييم غير موجود");

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "تم حذف التقييم بنجاح"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }

        // GET: api/Reviews/Stats
        [HttpGet("Stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var totalReviews = await _context.Reviews.CountAsync();
                var approvedReviews = await _context.Reviews.CountAsync(r => r.Status == ReviewStatus.Approved);
                var pendingReviews = await _context.Reviews.CountAsync(r => r.Status == ReviewStatus.Pending);
                var averageRating = await _context.Reviews
                    .Where(r => r.Status == ReviewStatus.Approved)
                    .AverageAsync(r => (double?)r.Rating) ?? 0;

                return Ok(new
                {
                    TotalReviews = totalReviews,
                    ApprovedReviews = approvedReviews,
                    PendingReviews = pendingReviews,
                    AverageRating = Math.Round(averageRating, 1)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ: {ex.Message}");
            }
        }
    }

    // فئات الطلبات
    public class CreateReviewRequest
    {
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public bool IsVerifiedPurchase { get; set; }
    }
}