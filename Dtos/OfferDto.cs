using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    // DTO لإنشاء عرض جديد
    public class CreateOfferDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Range(0, 100)]
        public decimal DiscountPercent { get; set; }
        
        public DateTime StartDate { get; set; } = DateTime.Now;
        
        public DateTime EndDate { get; set; } = DateTime.Now.AddDays(30);
        
        public string ImageUrl { get; set; } = string.Empty;
    }
    
    // DTO لتحديث عرض
    public class UpdateOfferDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Range(0, 100)]
        public decimal DiscountPercent { get; set; }
        
        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }
        
        public string ImageUrl { get; set; } = string.Empty;
        
        public bool IsActive { get; set; }
    }
    
    // DTO للعرض المبسط (للعرض فقط)
    public class OfferSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public int DaysRemaining { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }
}