using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class CreateShippingCarrierDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Cost { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string DeliveryTime { get; set; } = string.Empty; // مثال: "3-5 أيام"
        
        public string ContactInfo { get; set; } = string.Empty;
        
        public string Website { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}