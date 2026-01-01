using System;
using Luxe.Api.Entities;
using Luxe.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            Console.WriteLine("🗑️  Deleting old database...");
            context.Database.EnsureDeleted();

            Console.WriteLine("🔄 Creating new database...");
            context.Database.EnsureCreated();

            // 1. إضافة Categories
            if (!context.Categories.Any())
            {
                Console.WriteLine("📁 Adding Categories...");
                context.Categories.AddRange(
                    new Category 
                    { 
                        Name = "Living Room",
                        Description = "Discover stylish and comfortable living room furniture sets",
                        ImageUrl = "/images/categories/milano-luxury-italian-sofa-suites-rosa-800x500.jpg"
                    },
                    new Category 
                    { 
                        Name = "Bedroom",
                        Description = "Create your perfect sanctuary with our bedroom collections",
                        ImageUrl = "/images/categories/king size.jpg"
                    },
                    new Category 
                    { 
                        Name = "Dining Room",
                        Description = "Elegant dining tables and chairs for family gatherings",
                        ImageUrl = "/images/categories/dining-taple.jpg"
                    },
                    new Category 
                    { 
                        Name = "Office",
                        Description = "Ergonomic office furniture for productive work spaces",
                        ImageUrl = "/images/categories/office-chair.jpg"
                    },
                    new Category 
                    { 
                        Name = "Outdoor",
                        Description = "Durable and weather-resistant outdoor furniture",
                        ImageUrl = "/images/categories/patio.jpg"
                    }
                );
            }
            
            context.SaveChanges();
            
            // 2. إضافة Products
            if (!context.Products.Any())
            {
                Console.WriteLine("🛋️ Adding Products...");
                
                var products = new List<Product>
                {
                    // Living Room
                    new Product
                    {
                        Name = "Milano Luxury Sofa",
                        SKU = "MLN-SOF-001",
                        Description = "Premium Italian leather sofa with chrome legs. 3-seater with premium cushioning.",
                        Category = "Living Room",
                        Material = "Italian Leather",
                        Brand = "Milano Collection",
                        Price = 2499,
                        SalePrice = 1999,
                        StockQuantity = 25,
                        AlertQuantity = 5,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/milano-luxury-italian-sofa-suites-rosa-800x500.jpg"
                    },
                    new Product
                    {
                        Name = "Velvet Accent Chair",
                        SKU = "VLV-CHAIR-002",
                        Description = "Luxury velvet accent chair with gold metal legs. Perfect for reading corners.",
                        Category = "Living Room",
                        Material = "Velvet Fabric",
                        Brand = "Velvet Dreams",
                        Price = 749,
                        SalePrice = 649,
                        StockQuantity = 18,
                        AlertQuantity = 4,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                                               ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/velvet.jpg"
                    },
                    new Product
                    {
                        Name = "Marble Coffee Table",
                        SKU = "MRB-TABLE-003",
                        Description = "Carrara marble coffee table with gold metal base. Elegant centerpiece.",
                        Category = "Living Room",
                        Material = "Marble, Metal",
                        Brand = "Marble Masters",
                        Price = 1299,
                        SalePrice = 1099,
                        StockQuantity = 12,
                        AlertQuantity = 3,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/marable.jpg"
                    },
                    new Product
                    {
                        Name = "Modern TV Stand",
                        SKU = "TV-STAND-004",
                        Description = "Minimalist TV stand with oak finish and hidden storage compartments.",
                        Category = "Living Room",
                        Material = "Oak Wood, Metal",
                        Brand = "Modern Living",
                        Price = 899,
                        SalePrice = 749,
                        StockQuantity = 20,
                        AlertQuantity = 5,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/tv stand.jpg"
                    },

                    // Bedroom
                    new Product
                    {
                        Name = "King Size Platform Bed",
                        SKU = "BED-KING-101",
                        Description = "Minimalist king size platform bed with oak wood finish and under-bed storage.",
                        Category = "Bedroom",
                        Material = "Oak Wood, Fabric",
                        Brand = "Sleep Haven",
                        Price = 1899,
                        SalePrice = 1599,
                        StockQuantity = 15,
                        AlertQuantity = 4,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/king size.jpg"
                    },
                    new Product
                    {
                        Name = "Dresser with Mirror",
                        SKU = "DRESSER-102",
                        Description = "5-drawer dresser with attached mirror and soft-close drawers.",
                        Category = "Bedroom",
                        Material = "Walnut Wood",
                        Brand = "Classic Bedrooms",
                        Price = 1199,
                        SalePrice = 999,
                        StockQuantity = 22,
                        AlertQuantity = 6,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/dresser.jpg"
                    },
                    new Product
                    {
                        Name = "Nightstand with Charging",
                        SKU = "NIGHTSTAND-103",
                        Description = "Modern nightstand with wireless charging and USB ports.",
                        Category = "Bedroom",
                        Material = "MDF, Metal",
                        Brand = "Smart Furniture",
                        Price = 349,
                        SalePrice = 299,
                        StockQuantity = 30,
                        AlertQuantity = 8,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/nightstand.jpg"
                    },

                    // Dining Room
                    new Product
                    {
                        Name = "Walnut Dining Table",
                        SKU = "DINE-TABLE-201",
                        Description = "Solid walnut dining table with steel legs. Extends to seat 8 people.",
                        Category = "Dining Room",
                        Material = "Walnut Wood, Steel",
                        Brand = "Walnut Collection",
                        Price = 1899,
                        SalePrice = 1599,
                        StockQuantity = 10,
                        AlertQuantity = 3,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/dining-taple.jpg"
                    },
                    new Product
                    {
                        Name = "Velvet Dining Chairs (Set of 4)",
                        SKU = "DINE-CHAIR-202",
                        Description = "Set of 4 velvet dining chairs with gold metal legs.",
                        Category = "Dining Room",
                        Material = "Velvet, Metal",
                        Brand = "Velvet Dreams",
                        Price = 799,
                        SalePrice = 699,
                        StockQuantity = 25,
                        AlertQuantity = 6,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/dining-chairs.jpg"
                    },
                    new Product
                    {
                        Name = "Buffet Cabinet",
                        SKU = "BUFFET-203",
                        Description = "Elegant buffet cabinet with glass doors and interior lighting.",
                        Category = "Dining Room",
                        Material = "Oak Wood, Glass",
                        Brand = "Classic Dining",
                        Price = 1499,
                        SalePrice = 1299,
                        StockQuantity = 8,
                        AlertQuantity = 2,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/buffet.jpg"
                    },

                    // Office
                    new Product
                    {
                        Name = "Executive Office Chair",
                        SKU = "OFFICE-CHAIR-301",
                        Description = "Ergonomic executive chair with premium leather and adjustable features.",
                        Category = "Office",
                        Material = "Genuine Leather, Metal",
                        Brand = "Executive Series",
                        Price = 899,
                        SalePrice = 749,
                        StockQuantity = 15,
                        AlertQuantity = 5,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/office-chair.jpg"
                    },
                    new Product
                    {
                        Name = "Standing Desk",
                        SKU = "STAND-DESK-302",
                        Description = "Electric standing desk with memory settings and cable management.",
                        Category = "Office",
                        Material = "Bamboo, Steel",
                        Brand = "Work Healthy",
                        Price = 799,
                        SalePrice = 699,
                        StockQuantity = 18,
                        AlertQuantity = 5,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/standing desk.jpg"
                    },
                    new Product
                    {
                        Name = "Bookshelf with Doors",
                        SKU = "BOOKSHELF-303",
                        Description = "Modern bookshelf with glass doors and adjustable shelves.",
                        Category = "Office",
                        Material = "MDF, Glass, Metal",
                        Brand = "Modern Office",
                        Price = 599,
                        SalePrice = 499,
                        StockQuantity = 22,
                        AlertQuantity = 6,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = true,
                        ArGlb = "/ar-models/glb/low_poly__sofa.glb",
                        ArUsdz = "/ar-models/usdz/Low_Poly__Sofa.usdz",
                        ImageUrl = "/images/products/bookshelf.jpg"
                    },

                    // Outdoor
                    new Product
                    {
                        Name = "Patio Dining Set",
                        SKU = "PATIO-SET-401",
                        Description = "6-piece patio dining set with weather-resistant cushions.",
                        Category = "Outdoor",
                        Material = "Rattan, Cushion",
                        Brand = "Outdoor Living",
                        Price = 1299,
                        SalePrice = 1099,
                        StockQuantity = 12,
                        AlertQuantity = 3,
                        IsFeatured = true,
                        IsVisible = true,
                        ArEnabled = false,
                        ArGlb = "",
                        ArUsdz = "",
                        ImageUrl = "/images/products/patio.jpg"
                    },
                    new Product
                    {
                        Name = "Outdoor Lounge Chair",
                        SKU = "LOUNGE-CHAIR-402",
                        Description = "Comfortable outdoor lounge chair with adjustable backrest.",
                        Category = "Outdoor",
                        Material = "Teak Wood, Outdoor Fabric",
                        Brand = "Garden Comfort",
                        Price = 499,
                        SalePrice = 429,
                        StockQuantity = 20,
                        AlertQuantity = 5,
                        IsFeatured = false,
                        IsVisible = true,
                        ArEnabled = false,
                        ArGlb = "",
                        ArUsdz = "",
                        ImageUrl = "/images/products/lounge chair.jpg"
                    }
                };
                
                context.Products.AddRange(products);
                context.SaveChanges();
            }
            
            // 3. إضافة Analytics Data
            if (!context.RevenueStats.Any())
            {
                Console.WriteLine("📊 Adding Analytics Data...");
                context.RevenueStats.Add(new RevenueStats
                {
                    TotalRevenue = 284590,
                    TotalOrders = 1847,
                    ArSessions = 12438,
                    ConversionRate = 4.8m,
                    PeriodStart = DateTime.Now.AddDays(-7),
                    PeriodEnd = DateTime.Now
                });
            }

            if (!context.ArUsageStats.Any())
            {
                Console.WriteLine("📱 Adding AR Usage Stats...");
                context.ArUsageStats.Add(new ArUsageStats
                {
                    ArToPurchasePercent = 32.4m,
                    AvgSessionTime = new TimeSpan(0, 4, 32),
                    ReturnRate = 2.1m,
                    IOSUsersPercent = 58,
                    AndroidUsersPercent = 42
                });
            }

            

            if (!context.TopSellingProducts.Any())
            {
                Console.WriteLine("🏆 Adding Top Selling Products...");
                context.TopSellingProducts.AddRange(
                    new TopSellingProduct { ProductName = "Milano Luxury Sofa", Category = "Living Room", Price = 2499, SoldQuantity = 142 },
                    new TopSellingProduct { ProductName = "Walnut Dining Table", Category = "Dining Room", Price = 1899, SoldQuantity = 118 },
                    new TopSellingProduct { ProductName = "Executive Office Chair", Category = "Office", Price = 899, SoldQuantity = 96 }
                );
            }

            if (!context.TrafficSources.Any())
            {
                Console.WriteLine("🌐 Adding Traffic Sources...");
                context.TrafficSources.AddRange(
                    new TrafficSource { SourceName = "Organic Search", SessionsPercent = 42.3m, RevenuePercent = 5.2m },
                    new TrafficSource { SourceName = "Paid Ads", SessionsPercent = 28.7m, RevenuePercent = 8.4m }
                );
            }
            
            // 4. إضافة Orders
   if (!context.Orders.Any())
{
    Console.WriteLine("📦 Adding Orders...");
    
    var firstProduct = context.Products.FirstOrDefault(p => p.Name == "Milano Luxury Sofa");
    var productId = firstProduct?.Id ?? 1;
    
    context.Orders.Add(new Order
    {
        CustomerName = "Ahmed Ali",
        CustomerEmail = "ahmed@email.com",
        CustomerPhone = "+201234567890", // ⬅️ هذا السطر مهم!
        ShippingAddress = "123 Main St, Cairo, Egypt",
        BillingAddress = "123 Main St, Cairo, Egypt",
        Status = OrderStatus.Paid,
        Subtotal = 2499,
        Tax = 2499 * 0.07m,
        Shipping = 12.99m,
        TotalAmount = 2499 + (2499 * 0.07m) + 12.99m,
        IsPaid = true,
        PaidAt = DateTime.UtcNow.AddDays(-1),
        Notes = "",  // ⬅️ أضف هذا السطر
        // أو إذا عندك قيمة default في الـ Entity
        Items = new List<OrderItem>
        {
            new OrderItem
            {
                ProductId = productId,
                ProductName = "Milano Luxury Sofa",
                UnitPrice = 2499,
                Quantity = 1
            }
        }
    });
}
            
            // 5. إضافة Reviews
            if (!context.Reviews.Any())
            {
                Console.WriteLine("⭐ Adding Reviews...");
                
                var products = context.Products.ToList();
                
                var reviews = new List<Review>
                {
                    new Review
                    {
                        CustomerName = "Sarah Johnson",
                        ProductName = products[0].Name,
                        ProductId = products[0].Id,
                        Comment = "Absolutely stunning sofa! The quality is exceptional.",
                        Rating = 5,
                        Status = ReviewStatus.Approved,
                        IsVerifiedPurchase = true,
                        CreatedAt = DateTime.Now.AddDays(-2),
                        HelpfulCount = 12
                    },
                    new Review
                    {
                        CustomerName = "Michael Chen",
                        ProductName = products[11].Name,
                        ProductId = products[11].Id,
                        Comment = "Perfect for long work hours. The ergonomic design is excellent.",
                        Rating = 5,
                        Status = ReviewStatus.Approved,
                        IsVerifiedPurchase = true,
                        CreatedAt = DateTime.Now.AddDays(-5),
                        HelpfulCount = 8
                    },
                    new Review
                    {
                        CustomerName = "Emma Williams",
                        ProductName = products[8].Name,
                        ProductId = products[8].Id,
                        Comment = "Beautiful craftsmanship! The walnut finish is gorgeous.",
                        Rating = 4,
                        Status = ReviewStatus.Pending,
                        IsVerifiedPurchase = true,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new Review
                    {
                        CustomerName = "Ahmed Mohamed",
                        ProductName = products[1].Name,
                        ProductId = products[1].Id,
                        Comment = "Chair is comfortable but a bit expensive.",
                        Rating = 3,
                        Status = ReviewStatus.Approved,
                        IsVerifiedPurchase = false,
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Review
                    {
                        CustomerName = "Fatima Ali",
                        ProductName = products[5].Name,
                        ProductId = products[5].Id,
                        Comment = "Great value for money, highly recommended!",
                        Rating = 5,
                        Status = ReviewStatus.Approved,
                        IsVerifiedPurchase = true,
                        CreatedAt = DateTime.Now.AddDays(-7),
                        HelpfulCount = 5
                    }
                };
                
                context.Reviews.AddRange(reviews);
            }
            
            // 6. إضافة Team Members
            if (!context.TeamMembers.Any())
            {
                Console.WriteLine("👥 Adding Team Members...");
                context.TeamMembers.AddRange(
                    new TeamMember
                    {
                        Name = "James Anderson",
                        Role = "Founder & CEO",
                        Bio = "Visionary entrepreneur with 15+ years in luxury retail",
                        ImageUrl = "/images/team/james.jpg"
                    },
                    new TeamMember
                    {
                        Name = "Sofia Martinez", 
                        Role = "Chief Design Officer",
                        Bio = "Award-winning designer curating exceptional furniture collections",
                        ImageUrl = "/images/team/sofia.jpg"
                    },
                    new TeamMember
                    {
                        Name = "David Chen",
                        Role = "CTO & AR Specialist",
                        Bio = "AR technology pioneer revolutionizing e-commerce experience",
                        ImageUrl = "/images/team/david.jpg"
                    }
                );
            }
            
            // 7. إضافة FAQs
            if (!context.Faqs.Any())
            {
                Console.WriteLine("❓ Adding FAQs...");
                context.Faqs.AddRange(
                    new Faq
                    {
                        Question = "How does the AR feature work?",
                        Answer = "Our AR feature lets you place 3D models of furniture in your space via smartphone or tablet.",
                        Category = "AR Experience"
                    },
                    new Faq
                    {
                        Question = "What is your return policy?",
                        Answer = "You can return products within 30 days of delivery in original condition.",
                        Category = "Shipping & Returns"
                    },
                    new Faq
                    {
                        Question = "Do you offer customization options?",
                        Answer = "Yes, we provide personalized customization for many furniture pieces.",
                        Category = "General"
                    },
                    new Faq
                    {
                        Question = "What devices support AR viewing?",
                        Answer = "Most modern iOS and Android devices with AR capabilities.",
                        Category = "AR Experience"
                    }
                );
            }
            
            // 8. إضافة Shipping Rates
            if (!context.ShippingRates.Any())
            {
                Console.WriteLine("🚚 Adding Shipping Rates...");
                context.ShippingRates.AddRange(
                    new ShippingRate { Region = "Domestic", MinWeight = 0, MaxWeight = 10, Price = 12.99m },
                    new ShippingRate { Region = "Domestic", MinWeight = 11, MaxWeight = 25, Price = 24.99m },
                    new ShippingRate { Region = "International", MinWeight = 0, MaxWeight = 10, Price = 45.99m },
                    new ShippingRate { Region = "Express", MinWeight = 0, MaxWeight = 10, Price = 29.99m }
                );
            }
            
            // 9. إضافة User Profile
            if (!context.UserProfiles.Any())
            {
                Console.WriteLine("👤 Adding User Profile...");
                context.UserProfiles.Add(new UserProfile
                {
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@email.com",
                    Phone = "+1 (555) 123-4567",
                    MembershipStatus = "Gold",
                    TotalOrders = 12,
                    TotalSpent = 8247m,
                    WishlistCount = 5
                });
            }

            // 10. إضافة Shopping Cart
            if (!context.ShoppingCarts.Any())
            {
                Console.WriteLine("🛒 Adding Shopping Cart...");
                var cart = new ShoppingCart
                {
                    Shipping = 12.99m,
                    Discount = 50.00m,
                    Tax = 124.68m,
                    TotalAmount = 3584.67m,
                    Items = new List<CartItem>
                    {
                        new CartItem 
                        { 
                            ProductId = 1, 
                            ProductName = "Milano Luxury Sofa", 
                            UnitPrice = 2499, 
                            Quantity = 1, 
                            ARInfo = "AR Ready, Color: Beige, Model: MLN-SOF-001" 
                        },
                        new CartItem 
                        { 
                            ProductId = 11, 
                            ProductName = "Executive Office Chair", 
                            UnitPrice = 899, 
                            Quantity = 1, 
                            ARInfo = "AR Ready, Color: Black, Model: EXEC-CHAIR-001" 
                        }
                    }
                };
                context.ShoppingCarts.Add(cart);
            }

            // 11. إضافة Wishlist Items
            if (!context.WishlistItems.Any())
            {
                Console.WriteLine("💖 Adding Wishlist Items...");
                context.WishlistItems.AddRange(
                    new WishlistItem 
                    { 
                        ProductName = "Milano Luxury Sofa", 
                        Description = "Premium Italian leather with oak frame", 
                        Price = 2499, 
                        QuantitySaved = 24, 
                        ArEnabled = true, 
                        ImageUrl = "/images/products/sofa-milano.jpg" 
                    },
                    new WishlistItem 
                    { 
                        ProductName = "Velvet Accent Chair", 
                        Description = "Emerald velvet with brass legs", 
                        Price = 749, 
                        QuantitySaved = 18, 
                        ArEnabled = true, 
                        ImageUrl = "/images/products/velvet-chair.jpg" 
                    }
                );
            }

            

            // 12. إضافة Sustainability Points
            if (!context.SustainabilityPoints.Any())
            {
                Console.WriteLine("🌱 Adding Sustainability Points...");
                context.SustainabilityPoints.AddRange(
                    new SustainabilityPoint 
                    { 
                        Title = "Sustainable Materials", 
                        Description = "FSC-certified wood and eco-friendly fabrics in all products", 
                        IconUrl = "/images/icons/materials.png" 
                    },
                    new SustainabilityPoint 
                    { 
                        Title = "Circular Economy", 
                        Description = "Furniture take-back and recycling programs", 
                        IconUrl = "/images/icons/circular.png" 
                    }
                );
            }
            
            // حفظ كل شيء
            try
            {
                context.SaveChanges();
                Console.WriteLine("✅ Database seeded successfully!");
                Console.WriteLine($"📦 Products: {context.Products.Count()}");
                Console.WriteLine($"⭐ Reviews: {context.Reviews.Count()}");
                Console.WriteLine($"📊 Orders: {context.Orders.Count()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"📌 Inner Error: {ex.InnerException.Message}");
                }
            }
        }

        public static void CreateUploadDirectories(IWebHostEnvironment env)
        {
            Console.WriteLine("📁 Creating upload directories...");
            
            // ⬇️ هذه المجلدات ستُنشأ تلقائياً
            var baseDirs = new[] { "images", "ar-models", "uploads" };
            var imageSubDirs = new[] { "products", "offers", "team", "clients", "categories" };
            var arSubDirs = new[] { "glb", "usdz", "previews" };

            foreach (var baseDir in baseDirs)
            {
                var basePath = Path.Combine(env.WebRootPath, baseDir);
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                    Console.WriteLine($"✅ Created: /{baseDir}/");
                }

                // إنشاء المجلدات الفرعية للصور
                if (baseDir == "images")
                {
                    foreach (var subDir in imageSubDirs)
                    {
                        var subPath = Path.Combine(basePath, subDir);
                        if (!Directory.Exists(subPath))
                        {
                            Directory.CreateDirectory(subPath);
                            Console.WriteLine($"   └── {subDir}/");
                        }
                    }
                }

                // إنشاء المجلدات الفرعية لـ AR
                if (baseDir == "ar-models")
                {
                    foreach (var subDir in arSubDirs)
                    {
                        var subPath = Path.Combine(basePath, subDir);
                        if (!Directory.Exists(subPath))
                        {
                            Directory.CreateDirectory(subPath);
                            Console.WriteLine($"   └── {subDir}/");
                        }
                    }
                }
            }
        }
    }
}