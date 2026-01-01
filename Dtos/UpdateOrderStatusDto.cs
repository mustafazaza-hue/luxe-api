using Luxe.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public OrderStatus Status { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        
        public string TrackingNumber { get; set; } = string.Empty;
        
        public string ShippingCarrier { get; set; } = string.Empty;
        
        public DateTime? EstimatedDelivery { get; set; }
        
        // دالة للتحقق من الحالة
        public bool IsValidStatus()
        {
            return Enum.IsDefined(typeof(OrderStatus), Status);
        }
    }
}