using Luxe.Api.Entities;

public class FurnitureCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int ProductCount { get; set; }

        // Navigation
        public List<FurnitureProduct> Products { get; set; } = new();
    }