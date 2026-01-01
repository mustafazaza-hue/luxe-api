namespace Luxe.Api.Entities
{
    public class TopSellingProduct
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int SoldQuantity { get; set; }
    }

}
