namespace Luxe.Api.Enums
{
    public enum OrderStatus
    {
        // الحالات الأساسية
        Pending = 1,        // قيد الانتظار
        Processing = 2,     // قيد المعالجة
        Paid = 3,          // مدفوع
        Shipped = 4,       // تم الشحن
        Delivered = 5,     // تم التسليم
        Completed = 6,     // مكتمل
        
        // حالات المشاكل
        OnHold = 7,        // مؤقت
        Cancelled = 8,     // ملغي
        Refunded = 9,      // تم الاسترداد
        Failed = 10,       // فشل
        
        // حالات خاصة
        Returned = 11,     // مرتجع
        Exchanged = 12,    // تم الاستبدال
        PartiallyShipped = 13,  // تم شحن جزئياً
        BackOrdered = 14   // طلب مؤجل
    }

    // Extension methods لتحسين استخدام الـ Enum
    public static class OrderStatusExtensions
    {
        public static string ToDisplayString(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "قيد الانتظار",
                OrderStatus.Processing => "قيد المعالجة",
                OrderStatus.Paid => "مدفوع",
                OrderStatus.Shipped => "تم الشحن",
                OrderStatus.Delivered => "تم التسليم",
                OrderStatus.Completed => "مكتمل",
                OrderStatus.OnHold => "مؤقت",
                OrderStatus.Cancelled => "ملغي",
                OrderStatus.Refunded => "تم الاسترداد",
                OrderStatus.Failed => "فشل",
                OrderStatus.Returned => "مرتجع",
                OrderStatus.Exchanged => "تم الاستبدال",
                OrderStatus.PartiallyShipped => "تم شحن جزئياً",
                OrderStatus.BackOrdered => "طلب مؤجل",
                _ => status.ToString()
            };
        }

        public static string GetCssClass(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "badge bg-warning",
                OrderStatus.Processing => "badge bg-info",
                OrderStatus.Paid => "badge bg-primary",
                OrderStatus.Shipped => "badge bg-primary",
                OrderStatus.Delivered => "badge bg-success",
                OrderStatus.Completed => "badge bg-success",
                OrderStatus.OnHold => "badge bg-secondary",
                OrderStatus.Cancelled => "badge bg-danger",
                OrderStatus.Refunded => "badge bg-danger",
                OrderStatus.Failed => "badge bg-danger",
                OrderStatus.Returned => "badge bg-warning",
                OrderStatus.Exchanged => "badge bg-info",
                OrderStatus.PartiallyShipped => "badge bg-primary",
                OrderStatus.BackOrdered => "badge bg-secondary",
                _ => "badge bg-secondary"
            };
        }

        public static bool IsActive(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => true,
                OrderStatus.Processing => true,
                OrderStatus.Paid => true,
                OrderStatus.Shipped => true,
                OrderStatus.Delivered => false,
                OrderStatus.Completed => false,
                OrderStatus.OnHold => true,
                OrderStatus.Cancelled => false,
                OrderStatus.Refunded => false,
                OrderStatus.Failed => false,
                OrderStatus.Returned => false,
                OrderStatus.Exchanged => false,
                OrderStatus.PartiallyShipped => true,
                OrderStatus.BackOrdered => true,
                _ => true
            };
        }

        public static bool IsFinal(this OrderStatus status)
        {
            return !IsActive(status);
        }

        public static List<OrderStatus> GetNextPossibleStatuses(this OrderStatus currentStatus)
        {
            return currentStatus switch
            {
                OrderStatus.Pending => new List<OrderStatus> 
                    { OrderStatus.Processing, OrderStatus.Cancelled, OrderStatus.OnHold },
                
                OrderStatus.Processing => new List<OrderStatus> 
                    { OrderStatus.Paid, OrderStatus.Cancelled, OrderStatus.OnHold },
                
                OrderStatus.Paid => new List<OrderStatus> 
                    { OrderStatus.Shipped, OrderStatus.PartiallyShipped, OrderStatus.Cancelled, OrderStatus.OnHold },
                
                OrderStatus.Shipped => new List<OrderStatus> 
                    { OrderStatus.Delivered, OrderStatus.Completed, OrderStatus.Returned },
                
                OrderStatus.PartiallyShipped => new List<OrderStatus> 
                    { OrderStatus.Shipped, OrderStatus.Delivered, OrderStatus.Completed },
                
                OrderStatus.Delivered => new List<OrderStatus> 
                    { OrderStatus.Completed, OrderStatus.Returned },
                
                OrderStatus.OnHold => new List<OrderStatus> 
                    { OrderStatus.Processing, OrderStatus.Cancelled },
                
                OrderStatus.Returned => new List<OrderStatus> 
                    { OrderStatus.Refunded, OrderStatus.Exchanged },
                
                _ => new List<OrderStatus>()
            };
        }

        public static bool CanTransitionTo(this OrderStatus currentStatus, OrderStatus nextStatus)
        {
            return GetNextPossibleStatuses(currentStatus).Contains(nextStatus);
        }

        public static string GetDescription(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "الطلب تم استلامه ولم تتم معالجته بعد",
                OrderStatus.Processing => "الطلب قيد المعالجة والتحضير",
                OrderStatus.Paid => "تم تأكيد الدفع بنجاح",
                OrderStatus.Shipped => "تم شحن الطلب بالكامل",
                OrderStatus.Delivered => "تم تسليم الطلب للعميل",
                OrderStatus.Completed => "تم الانتهاء من الطلب بنجاح",
                OrderStatus.OnHold => "الطلب متوقف مؤقتاً لسبب ما",
                OrderStatus.Cancelled => "تم إلغاء الطلب",
                OrderStatus.Refunded => "تم استرداد المبلغ للعميل",
                OrderStatus.Failed => "فشل في معالجة الطلب",
                OrderStatus.Returned => "تم إرجاع الطلب",
                OrderStatus.Exchanged => "تم استبدال الطلب",
                OrderStatus.PartiallyShipped => "تم شحن جزء من الطلب فقط",
                OrderStatus.BackOrdered => "الطلب مؤجل بسبب نقص في المخزون",
                _ => "حالة غير معروفة"
            };
        }

        public static bool RequiresRefund(this OrderStatus status)
        {
            return status == OrderStatus.Cancelled || 
                   status == OrderStatus.Refunded || 
                   status == OrderStatus.Returned;
        }

        public static bool RequiresShippingUpdate(this OrderStatus status)
        {
            return status == OrderStatus.Shipped || 
                   status == OrderStatus.Delivered || 
                   status == OrderStatus.PartiallyShipped;
        }

        public static OrderStatusGroup GetStatusGroup(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => OrderStatusGroup.New,
                OrderStatus.Processing => OrderStatusGroup.Processing,
                OrderStatus.Paid => OrderStatusGroup.Paid,
                OrderStatus.Shipped => OrderStatusGroup.Shipped,
                OrderStatus.Delivered => OrderStatusGroup.Delivered,
                OrderStatus.Completed => OrderStatusGroup.Completed,
                OrderStatus.OnHold => OrderStatusGroup.Hold,
                OrderStatus.Cancelled => OrderStatusGroup.Cancelled,
                OrderStatus.Refunded => OrderStatusGroup.Refunded,
                OrderStatus.Failed => OrderStatusGroup.Failed,
                OrderStatus.Returned => OrderStatusGroup.Returned,
                OrderStatus.Exchanged => OrderStatusGroup.Exchanged,
                OrderStatus.PartiallyShipped => OrderStatusGroup.Shipped,
                OrderStatus.BackOrdered => OrderStatusGroup.Hold,
                _ => OrderStatusGroup.Other
            };
        }
    }

    // تصنيف الحالات إلى مجموعات
    public enum OrderStatusGroup
    {
        New = 1,        // طلبات جديدة
        Processing = 2, // قيد المعالجة
        Paid = 3,       // مدفوعة
        Shipped = 4,    // مشحونة
        Delivered = 5,  // مسلمة
        Completed = 6,  // مكتملة
        Hold = 7,       // مؤقتة
        Cancelled = 8,  // ملغاة
        Refunded = 9,   // مستردة
        Failed = 10,    // فاشلة
        Returned = 11,  // مرتجعة
        Exchanged = 12, // مستبدلة
        Other = 13      // أخرى
    }

    // فئة لتعريف مسارات التحول المسموح بها
    public static class OrderStatusTransitions
    {
        private static readonly Dictionary<OrderStatus, List<OrderStatus>> AllowedTransitions = new()
        {
            [OrderStatus.Pending] = new() { OrderStatus.Processing, OrderStatus.Cancelled, OrderStatus.OnHold },
            [OrderStatus.Processing] = new() { OrderStatus.Paid, OrderStatus.Cancelled, OrderStatus.OnHold },
            [OrderStatus.Paid] = new() { OrderStatus.Shipped, OrderStatus.PartiallyShipped, OrderStatus.Cancelled },
            [OrderStatus.Shipped] = new() { OrderStatus.Delivered, OrderStatus.Completed, OrderStatus.Returned },
            [OrderStatus.PartiallyShipped] = new() { OrderStatus.Shipped, OrderStatus.Delivered, OrderStatus.Completed },
            [OrderStatus.Delivered] = new() { OrderStatus.Completed, OrderStatus.Returned },
            [OrderStatus.Completed] = new() { OrderStatus.Returned },
            [OrderStatus.OnHold] = new() { OrderStatus.Processing, OrderStatus.Cancelled },
            [OrderStatus.Cancelled] = new() { },
            [OrderStatus.Refunded] = new() { },
            [OrderStatus.Failed] = new() { },
            [OrderStatus.Returned] = new() { OrderStatus.Refunded, OrderStatus.Exchanged },
            [OrderStatus.Exchanged] = new() { OrderStatus.Shipped },
            [OrderStatus.BackOrdered] = new() { OrderStatus.Processing, OrderStatus.Cancelled }
        };

        public static bool IsTransitionAllowed(OrderStatus from, OrderStatus to)
        {
            if (!AllowedTransitions.ContainsKey(from))
                return false;

            return AllowedTransitions[from].Contains(to);
        }

        public static List<OrderStatus> GetAllowedTransitions(OrderStatus from)
        {
            return AllowedTransitions.ContainsKey(from) 
                ? AllowedTransitions[from] 
                : new List<OrderStatus>();
        }
    }
}