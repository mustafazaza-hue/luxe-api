namespace Luxe.Api.Entities
{
    public class ClientOrder
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string OrderNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; }
        public DateTime? DeliveryDate { get; set; }
        
        // Navigation
        public Client Client { get; set; }
    }
}