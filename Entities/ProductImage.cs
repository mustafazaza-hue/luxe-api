namespace Luxe.Api.Entities
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ImageUrl { get; set; }  // المسار التلقائي
        public string? FileName { get; set; }   // اسم الملف الأصلي
        public long FileSize { get; set; }     // حجم الملف
        public int DisplayOrder { get; set; } = 0; // ترتيب العرض
        public bool IsPrimary { get; set; } = false;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        // العلاقة مع المنتج
        public virtual Product? Product { get; set; }
    }
}