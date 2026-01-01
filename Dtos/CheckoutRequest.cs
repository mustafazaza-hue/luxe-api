using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class CheckoutRequest
    {
        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required]
        [Phone]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        public string BillingAddress { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "Cash";
        
        public string Notes { get; set; } = string.Empty;
        
        [Required]
        public List<CheckoutItemDto> Items { get; set; } = new();
        
        public int? ShippingCarrierId { get; set; }
        
        public string PromoCode { get; set; } = string.Empty;
        
        // دالة لحساب المجموع
        public decimal CalculateSubtotal()
        {
            return Items.Sum(item => item.GetTotal());
        }
        
        // دالة للتحقق من البيانات
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(CustomerName) &&
                   !string.IsNullOrEmpty(CustomerEmail) &&
                   !string.IsNullOrEmpty(CustomerPhone) &&
                   !string.IsNullOrEmpty(ShippingAddress) &&
                   Items.Any();
        }
    }
}