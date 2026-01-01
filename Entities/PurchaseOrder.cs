namespace Luxe.Api.Entities
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        // Shipping Info
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        // Payment Info
        public string PaymentMethod { get; set; } = string.Empty;

        // Order Totals
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }

        // Navigation
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }

}
