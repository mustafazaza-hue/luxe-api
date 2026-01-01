namespace Luxe.Api.Entities
{
    public class PurchaseOrderItem
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public string Variant { get; set; } = string.Empty; // Color / Size
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

}
