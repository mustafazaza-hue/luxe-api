using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Dtos
{
    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Material { get; set; }
        public string? Brand { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal? Price { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? SalePrice { get; set; }
        
        [Range(0, int.MaxValue)]
        public int? StockQuantity { get; set; }
        
        [Range(0, int.MaxValue)]
        public int? AlertQuantity { get; set; }
        
        public bool? IsFeatured { get; set; }
        public bool? IsVisible { get; set; }
        public bool? ArEnabled { get; set; }
        
        // فقط الخصائص الأساسية
        public string? ArGlb { get; set; }
        public string? ArUsdz { get; set; }
        public string? ImageUrl { get; set; }
    }
}