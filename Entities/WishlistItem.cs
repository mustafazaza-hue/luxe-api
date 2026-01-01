using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class WishlistItem
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public decimal Price { get; set; }
        
        [Required]
        public int Quantity { get; set; } = 1;
        
        public int QuantitySaved { get; set; } // عدد الأشخاص الذين حفظوا المنتج
        
        public bool ArEnabled { get; set; }
        
        public string ImageUrl { get; set; } = string.Empty;
        
        public string Category { get; set; } = string.Empty;
        
        public DateTime AddedDate { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedDate { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation property (اختياري)
        public Product Product { get; set; }
        
        // Methods
        public decimal GetTotal()
        {
            return Price * Quantity;
        }
        
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity > 0)
            {
                Quantity = newQuantity;
                UpdatedDate = DateTime.Now;
            }
        }
        
        public string GetTimeAgo()
        {
            var timeSpan = DateTime.Now - AddedDate;
            
            if (timeSpan.TotalDays >= 30)
                return $"منذ {Math.Floor(timeSpan.TotalDays / 30)} شهر";
            if (timeSpan.TotalDays >= 7)
                return $"منذ {Math.Floor(timeSpan.TotalDays / 7)} أسبوع";
            if (timeSpan.TotalDays >= 1)
                return $"منذ {Math.Floor(timeSpan.TotalDays)} يوم";
            if (timeSpan.TotalHours >= 1)
                return $"منذ {Math.Floor(timeSpan.TotalHours)} ساعة";
            
            return "الآن";
        }
    }
}