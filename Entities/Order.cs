using Luxe.Api.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Luxe.Api.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal Subtotal { get; set; }

        public decimal Tax { get; set; }

        public decimal Shipping { get; set; }

        public decimal TotalAmount { get; set; }

        // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
        // معلومات العميل - أضف هذه الخصائص
        // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
        [Required(ErrorMessage = "Customer name is required")]
        [MaxLength(100)]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Customer email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(100)]
        public string CustomerEmail { get; set; }

        // ⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️
        // ⚠️ هذه هي الخاصية المفقودة التي تسبب الخطأ!
        [Required(ErrorMessage = "Customer phone is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [MaxLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;
        // ⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️⬆️

        public string ShippingAddress { get; set; }

        public string BillingAddress { get; set; }

        public string PaymentMethod { get; set; } = "Credit Card";

        public string Notes { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaidAt { get; set; }

        public bool IsShipped { get; set; }

        public DateTime? ShippedAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? CancelledAt { get; set; }

        public string TrackingNumber { get; set; }

        public string ShippingCarrier { get; set; }

        [NotMapped]
        public List<StatusHistory> StatusHistory { get; set; } = new();

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        // دالة مساعدة لتحديث الحالة مع التحقق من المسار
        public bool TryUpdateStatus(OrderStatus newStatus, string notes = null)
        {
            if (!OrderStatusTransitions.IsTransitionAllowed(Status, newStatus))
            {
                return false;
            }

            var oldStatus = Status;
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            StatusHistory.Add(new StatusHistory
            {
                Status = newStatus,
                ChangedAt = DateTime.UtcNow,
                Notes = notes,
                ChangedFrom = oldStatus
            });

            // تحديث التواريخ حسب الحالة
            switch (newStatus)
            {
                case OrderStatus.Processing:
                    UpdatedAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Paid:
                    IsPaid = true;
                    PaidAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Shipped:
                    IsShipped = true;
                    ShippedAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Delivered:
                    DeliveredAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Completed:
                    CompletedAt = DateTime.UtcNow;
                    if (!IsPaid) IsPaid = true;
                    if (!IsShipped) IsShipped = true;
                    break;
                case OrderStatus.Cancelled:
                    CancelledAt = DateTime.UtcNow;
                    // إرجاع المنتجات للمخزون يتم في مستوى أعلى
                    break;
                case OrderStatus.OnHold:
                    // لا تغيير في التواريخ
                    break;
            }

            return true;
        }

        // دالة لإنشاء ملخص الطلب
        public string GetOrderSummary()
        {
            return $"{OrderNumber}: {CustomerName} - {TotalAmount:C} - {Status.ToDisplayString()}";
        }

        // دالة للتحقق من إمكانية الإلغاء
        public bool CanBeCancelled()
        {
            var nonCancellableStatuses = new[]
            {
                OrderStatus.Completed,
                OrderStatus.Delivered,
                OrderStatus.Shipped,
                OrderStatus.Cancelled,
                OrderStatus.Refunded
            };

            return !nonCancellableStatuses.Contains(Status);
        }

        // دالة للتحقق من إمكانية الاسترداد
        public bool CanBeRefunded()
        {
            var refundableStatuses = new[]
            {
                OrderStatus.Paid,
                OrderStatus.Completed,
                OrderStatus.Delivered
            };

            return refundableStatuses.Contains(Status) && !IsPaid;
        }
    }

    public class StatusHistory
    {
        public OrderStatus Status { get; set; }
        public DateTime ChangedAt { get; set; }
        public string Notes { get; set; }
        public OrderStatus? ChangedFrom { get; set; }
    }
}