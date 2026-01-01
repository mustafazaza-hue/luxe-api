using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class UpdateShippingCarrierDto
    {
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Range(0, double.MaxValue)]
        public decimal? Cost { get; set; }
        
        [MaxLength(50)]
        public string DeliveryTime { get; set; } = string.Empty;
        
        public string ContactInfo { get; set; } = string.Empty;
        
        public string Website { get; set; } = string.Empty;
        
        public bool? IsActive { get; set; }
        
        // دالة للتحقق إذا كان هناك تحديث
        public bool HasUpdates()
        {
            return !string.IsNullOrEmpty(Name) ||
                   !string.IsNullOrEmpty(Description) ||
                   Cost.HasValue ||
                   !string.IsNullOrEmpty(DeliveryTime) ||
                   !string.IsNullOrEmpty(ContactInfo) ||
                   !string.IsNullOrEmpty(Website) ||
                   IsActive.HasValue;
        }
    }
}