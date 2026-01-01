namespace Luxe.Api.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? SKU { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Material { get; set; }
        public string? Brand { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public int AlertQuantity { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsVisible { get; set; }
        public bool ArEnabled { get; set; }
        public string? ArGlb { get; set; }
        public string? ArUsdz { get; set; }
        public string? ImageUrl { get; set; }
            public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    }
}
