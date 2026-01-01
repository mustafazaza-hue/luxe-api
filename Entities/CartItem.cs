using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        
        public int ProductId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        public int Quantity { get; set; } = 1;
        
        public string? ARInfo { get; set; }
        
        public string ImageUrl { get; set; }
        
        public int ShoppingCartId { get; set; }
        
        // الآن ShoppingCart موجود
        public ShoppingCart ShoppingCart { get; set; }
    }
}