namespace Luxe.Api.Entities
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        
        public decimal Shipping { get; set; }
        
        public decimal Discount { get; set; }
        
        public decimal Tax { get; set; }
        
        public decimal TotalAmount { get; set; }
        
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
        
        public void CalculateTotal()
        {
            var subtotal = Items.Sum(i => i.UnitPrice * i.Quantity);
            TotalAmount = subtotal + Tax + Shipping - Discount;
        }
    }
}