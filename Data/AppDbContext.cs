using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== EXISTING CONFIGURATIONS ==========
            
            // TrafficSource
            modelBuilder.Entity<TrafficSource>()
                .Property(t => t.SessionsPercent)
                .HasPrecision(5, 2);
            modelBuilder.Entity<TrafficSource>()
                .Property(t => t.RevenuePercent)
                .HasPrecision(5, 2);

            // TopSellingProduct
            modelBuilder.Entity<TopSellingProduct>()
                .Property(p => p.Price)
                .HasPrecision(12, 2);

            // ShippingRate
            modelBuilder.Entity<ShippingRate>()
                .Property(s => s.MinWeight)
                .HasPrecision(8, 2);
            modelBuilder.Entity<ShippingRate>()
                .Property(s => s.MaxWeight)
                .HasPrecision(8, 2);
            modelBuilder.Entity<ShippingRate>()
                .Property(s => s.Price)
                .HasPrecision(12, 2);

            // RevenueStats
            modelBuilder.Entity<RevenueStats>()
                .Property(r => r.TotalRevenue)
                .HasPrecision(12, 2);
            modelBuilder.Entity<RevenueStats>()
                .Property(r => r.ConversionRate)
                .HasPrecision(5, 2);

            // Product
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(12, 2);
            modelBuilder.Entity<Product>()
                .Property(p => p.SalePrice)
                .HasPrecision(12, 2);

            // OrderItem
            modelBuilder.Entity<OrderItem>()
                .Property(o => o.UnitPrice)
                .HasPrecision(12, 2);

            // Order
modelBuilder.Entity<Order>(entity =>
{
    entity.HasKey(e => e.Id);
    
    entity.Property(e => e.CustomerName)
        .IsRequired()
        .HasMaxLength(100);
    
    entity.Property(e => e.CustomerEmail)
        .IsRequired()
        .HasMaxLength(100);
    
    entity.Property(e => e.CustomerPhone) // ⬅️ تأكد من وجود هذا
        .IsRequired()
        .HasMaxLength(20);
    
    entity.Property(e => e.ShippingAddress)
        .HasMaxLength(500);
    
    entity.Property(e => e.BillingAddress)
        .HasMaxLength(500);
    
    // ... باقي الكود
});

            // ArUsageStats
            modelBuilder.Entity<ArUsageStats>()
                .Property(a => a.ArToPurchasePercent)
                .HasPrecision(5, 2);
            modelBuilder.Entity<ArUsageStats>()
                .Property(a => a.ReturnRate)
                .HasPrecision(5, 2);

            // ========== WISHLIST UPDATES ==========

            // WishlistItem (محدث)
            modelBuilder.Entity<WishlistItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.ProductName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.Description)
                    .HasMaxLength(500);
                
                entity.Property(e => e.Price)
                    .HasPrecision(12, 2);
                
                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasDefaultValue(1);
                
                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(500);
                
                entity.Property(e => e.Category)
                    .HasMaxLength(100);
                
                entity.Property(e => e.Notes)
                    .HasMaxLength(1000);
                
                entity.Property(e => e.AddedDate)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");
                
                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);
                
                // العلاقة مع Product
                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                // فهارس للبحث السريع
                entity.HasIndex(e => e.ProductId);
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.AddedDate);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.ArEnabled);
            });

            // ========== OTHER CONFIGURATIONS ==========

            // ShoppingCart
            modelBuilder.Entity<ShoppingCart>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Discount)
                    .HasPrecision(18, 2);

                entity.Property(e => e.Shipping)
                    .HasPrecision(18, 2);

                entity.Property(e => e.Tax)
                    .HasPrecision(18, 2);

                entity.Property(e => e.TotalAmount)
                    .HasPrecision(18, 2);
            });

            // CartItem
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.Property(e => e.UnitPrice)
                    .HasPrecision(18, 2);
            });

            // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
            // Review - FIXED SECTION
            // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.ProductName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.Comment)
                    .IsRequired()
                    .HasMaxLength(1000);
                
                entity.Property(e => e.Rating)
                    .IsRequired();
                
                // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
                // FIX: Changed from .HasDefaultValue(1) to .HasDefaultValue(ReviewStatus.Pending)
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasDefaultValue(ReviewStatus.Pending); // ✅ CORRECT
                // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
                
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");
                
                // العلاقة مع المنتج
                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // PurchaseOrder
            modelBuilder.Entity<PurchaseOrder>()
                .Property(p => p.Subtotal)
                .HasPrecision(18, 2);
            modelBuilder.Entity<PurchaseOrder>()
                .Property(p => p.Shipping)
                .HasPrecision(18, 2);
            modelBuilder.Entity<PurchaseOrder>()
                .Property(p => p.Tax)
                .HasPrecision(18, 2);
            modelBuilder.Entity<PurchaseOrder>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            // PurchaseOrderItem
            modelBuilder.Entity<PurchaseOrderItem>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            // Client
            modelBuilder.Entity<Client>()
                .Property(c => c.TotalExpenditure)
                .HasPrecision(18, 2);

            // ClientOrder
            modelBuilder.Entity<ClientOrder>()
                .Property(o => o.Amount)
                .HasPrecision(18, 2);

            // FurnitureProduct
            modelBuilder.Entity<FurnitureProduct>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // FurnitureCategory
            modelBuilder.Entity<FurnitureCategory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
            });

            // FurnitureProduct العلاقات
            modelBuilder.Entity<FurnitureProduct>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                
                // العلاقة مع FurnitureCategory
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // UserAddress
            modelBuilder.Entity<UserAddress>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AddressLine1).IsRequired().HasMaxLength(200);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
                
                // العلاقة مع UserProfile
                entity.HasOne(e => e.UserProfile)
                    .WithMany()
                    .HasForeignKey(e => e.UserProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // UserPaymentMethod
            modelBuilder.Entity<UserPaymentMethod>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CardHolderName).HasMaxLength(100);
                
                // العلاقة مع UserProfile
                entity.HasOne(e => e.UserProfile)
                    .WithMany()
                    .HasForeignKey(e => e.UserProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ClientOrder العلاقات
            modelBuilder.Entity<ClientOrder>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).HasMaxLength(50);
                
                // العلاقة مع Client
                entity.HasOne(e => e.Client)
                    .WithMany()
                    .HasForeignKey(e => e.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AdminUser
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).HasMaxLength(50);
                
                // العلاقة مع AdminRole
                entity.HasOne(e => e.AdminRole)
                    .WithMany()
                    .HasForeignKey(e => e.AdminRoleId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // AdminRole
            modelBuilder.Entity<AdminRole>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // AdminPermission
            modelBuilder.Entity<AdminPermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.Module).HasMaxLength(50);
            });

            // TermsOfService
modelBuilder.Entity<TermsOfService>(entity =>
{
    entity.HasKey(e => e.Id);
    
    entity.Property(e => e.Title)
        .IsRequired()
        .HasMaxLength(200);
    
    entity.Property(e => e.Content)
        .HasMaxLength(10000);
    
    entity.Property(e => e.Version)
        .HasMaxLength(20);
    
    // ✅ أضف هذا:
    entity.Property(e => e.LastUpdated)
        .IsRequired()
        .HasDefaultValueSql("GETDATE()");
    
    entity.Property(e => e.IsActive)
        .IsRequired()
        .HasDefaultValue(true);
    
    entity.Property(e => e.RequireAcceptance)
        .IsRequired()
        .HasDefaultValue(true);
    
    entity.Property(e => e.CreatedAt)
        .IsRequired()
        .HasDefaultValueSql("GETDATE()");
});

            // ========== ADDITIONAL CONFIGURATIONS ==========

            // Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // Offer
            modelBuilder.Entity<Offer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
            });

            // Coupon


            // TeamMember
            modelBuilder.Entity<TeamMember>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Bio).HasMaxLength(500);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
            });

            // Achievement
            modelBuilder.Entity<Achievement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IconUrl).HasMaxLength(500);
            });

            // SustainabilityPoint
            modelBuilder.Entity<SustainabilityPoint>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IconUrl).HasMaxLength(500);
            });

            // Faq
            modelBuilder.Entity<Faq>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Question).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Answer).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.Category).HasMaxLength(50);
            });

            // UserProfile
            modelBuilder.Entity<UserProfile>(entity =>
{
    entity.HasKey(e => e.Id);
    
    entity.Property(e => e.FirstName)
        .IsRequired()
        .HasMaxLength(50);
    
    entity.Property(e => e.LastName)
        .IsRequired()
        .HasMaxLength(50);
    
    entity.Property(e => e.Email)
        .IsRequired()
        .HasMaxLength(100);
    
    entity.Property(e => e.Phone)
        .HasMaxLength(20);
    
    entity.Property(e => e.MembershipStatus)
        .HasMaxLength(50);
    
    entity.Property(e => e.TotalSpent)
        .HasPrecision(18, 2);
    
    // ✅ FIX: Add configuration for CreatedAt
    entity.Property(e => e.CreatedAt)
        .IsRequired()
        .HasDefaultValueSql("GETDATE()");
    
    entity.Property(e => e.IsActive)
        .IsRequired()
        .HasDefaultValue(true);
});

            // ShippingCarrier
            modelBuilder.Entity<ShippingCarrier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Cost).HasPrecision(10, 2);
                entity.Property(e => e.DeliveryTime).HasMaxLength(50);
            });

            // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
            // FIX: Add Coupon DbSet to DbSets section
            // ✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅✅
        }

        // DbSets
        public DbSet<ShippingCarrier> ShippingCarriers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShippingRate> ShippingRates { get; set; }
        public DbSet<RevenueStats> RevenueStats { get; set; }
        public DbSet<ArUsageStats> ArUsageStats { get; set; }
        public DbSet<TopSellingProduct> TopSellingProducts { get; set; }
        public DbSet<TrafficSource> TrafficSources { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<SustainabilityPoint> SustainabilityPoints { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientOrder> ClientOrders { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<UserPaymentMethod> UserPaymentMethods { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<AdminRole> AdminRoles { get; set; }
        public DbSet<AdminPermission> AdminPermissions { get; set; }
        public DbSet<FurnitureCategory> FurnitureCategories { get; set; }
        public DbSet<FurnitureProduct> FurnitureProducts { get; set; }
        public DbSet<TermsOfService> TermsOfServices { get; set; }
    }
}