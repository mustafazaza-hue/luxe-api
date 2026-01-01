using Luxe.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class Review
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        
        public bool IsVerifiedPurchase { get; set; }
        
        public int HelpfulCount { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // العلاقة مع المنتج (اختياري)
        public int? ProductId { get; set; }
        public Product Product { get; set; }
    }
}