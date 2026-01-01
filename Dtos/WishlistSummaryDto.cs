namespace Luxe.Api.Entities
{
    public class WishlistSummaryDto
    {
        public int TotalItems { get; set; }
        public decimal TotalValue { get; set; }
        public int ArReadyItems { get; set; }
        public int OutOfStockItems { get; set; }
        public List<WishlistItemDto> Items { get; set; } = new();
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public List<CategorySummary> Categories { get; set; } = new();
        
        // Methods
        public void CalculateFromItems(List<WishlistItem> items)
        {
            TotalItems = items.Count;
            TotalValue = items.Sum(item => item.GetTotal());
            ArReadyItems = items.Count(item => item.ArEnabled);
            OutOfStockItems = 0; // يمكن حسابها إذا كان لدينا مخزون المنتجات
            
            Items = items.Select(item => new WishlistItemDto
            {
                Id = item.Id,
                ProductName = item.ProductName,
                Price = item.Price,
                Quantity = item.Quantity,
                ImageUrl = item.ImageUrl,
                ARReady = item.ArEnabled,
                Category = item.Category,
                AddedDate = item.AddedDate,
                TimeAgo = item.GetTimeAgo()
            }).ToList();
            
            Categories = items.GroupBy(item => item.Category)
                .Select(g => new CategorySummary
                {
                    CategoryName = g.Key,
                    ItemCount = g.Count(),
                    TotalValue = g.Sum(item => item.GetTotal())
                })
                .OrderByDescending(c => c.ItemCount)
                .ToList();
            
            LastUpdated = DateTime.Now;
        }
    }
    
    public class WishlistItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool ARReady { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime AddedDate { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        
        public decimal GetTotal()
        {
            return Price * Quantity;
        }
    }
    
    public class CategorySummary
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal TotalValue { get; set; }
    }
}