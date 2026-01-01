using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Dtos
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string SKU { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Material { get; set; } = string.Empty;

        [Required]
        public string Brand { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SalePrice { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 10;

        [Range(0, int.MaxValue)]
        public int AlertQuantity { get; set; } = 5;

        public bool IsFeatured { get; set; } = false;
        public bool IsVisible { get; set; } = true;
        public bool ArEnabled { get; set; } = false;

        // فقط الخصائص الأساسية
        public string? ArGlb { get; set; }
        public string? ArUsdz { get; set; }
        public string? ImageUrl { get; set; }
    }
}