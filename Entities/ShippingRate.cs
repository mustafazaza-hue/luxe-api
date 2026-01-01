namespace Luxe.Api.Entities
{
    public class ShippingRate
    {
        public int Id { get; set; }
        public string Region { get; set; } // Domestic, International, Express
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal Price { get; set; }
    }
}
