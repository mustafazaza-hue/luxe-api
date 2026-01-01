using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class Offer
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [MaxLength(20)]
        public string? Code { get; set; } // كود الخصم (اختياري)
        
        [Range(0, 100)]
        public decimal? DiscountPercentage { get; set; } // Nullable لأن بعض العروض بدون خصم (مثل الشحن المجاني)
        
        [Required]
        public DateTime ValidFrom { get; set; } = DateTime.UtcNow;
        
        [Required]
        public DateTime ValidTo { get; set; } = DateTime.UtcNow.AddDays(30);
        
        [MaxLength(200)]
        public string? ImageUrl { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? Category { get; set; } // "All", "Living Room", "Bedroom", etc.
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // علاقة Many-to-Many مع المنتجات (إذا أردت)
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        
        // دالة للتحقق إذا كانت العروض سارية
        public bool IsValid()
        {
            var now = DateTime.UtcNow;
            return IsActive && now >= ValidFrom && now <= ValidTo;
        }
        
        // دالة للحصول على الأيام المتبقية
        public int DaysRemaining()
        {
            if (!IsValid()) return 0;
            
            var remaining = ValidTo - DateTime.UtcNow;
            return (int)Math.Ceiling(remaining.TotalDays);
        }
        
        // دالة تطبيق الخصم على سعر المنتج
        public decimal ApplyDiscount(decimal originalPrice)
        {
            if (!IsValid() || DiscountPercentage == null || DiscountPercentage == 0)
                return originalPrice;
            
            var discountAmount = originalPrice * (DiscountPercentage.Value / 100);
            return originalPrice - discountAmount;
        }
        
        // دالة للحصول على حالة العرض
        public string GetStatus()
        {
            var now = DateTime.UtcNow;
            
            if (!IsActive) return "Inactive";
            if (now < ValidFrom) return "Upcoming";
            if (now > ValidTo) return "Expired";
            return "Active";
        }
    }
}