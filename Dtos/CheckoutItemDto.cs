using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class CheckoutItemDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
        
        public string ImageUrl { get; set; } = string.Empty;
        
        public bool ARReady { get; set; }
        
        // دالة لحساب المجموع
        public decimal GetTotal()
        {
            return Price * Quantity;
        }
    }
}