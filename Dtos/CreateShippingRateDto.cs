using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class CreateShippingRateDto
    {
        [Required]
        [MaxLength(100)]
        public string Region { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal MinWeight { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal MaxWeight { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        
        // دالة للتحقق من النطاق
        public bool IsValidWeightRange()
        {
            return MaxWeight > MinWeight;
        }
    }
}