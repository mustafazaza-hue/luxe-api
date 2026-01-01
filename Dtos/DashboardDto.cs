namespace Luxe.Api.DTOs
{
    public class DashboardOverviewDto
    {
        public decimal TotalSales { get; set; }
        public double SalesGrowth { get; set; }
        public int DailyVisitors { get; set; }
        public double VisitorsGrowth { get; set; }
        public int PendingOrders { get; set; }
        public int ArInteractions { get; set; }
        public double ArGrowth { get; set; }
        public List<BestSellingProductDto> BestSellingProducts { get; set; }
        public List<RecentActivityDto> RecentActivities { get; set; }
    }

    public class SalesOverviewDto
    {
        public decimal CurrentMonthSales { get; set; }
        public decimal LastMonthSales { get; set; }
        public double GrowthPercentage { get; set; }
        public List<DailySalesDto> DailySales { get; set; }
    }

    public class DailySalesDto
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public int OrdersCount { get; set; }
    }

    public class BestSellingProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
        public double GrowthPercentage { get; set; }
    }

    public class RecentActivityDto
    {
        public string Type { get; set; } // "order", "ar", "shipment", "review"
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string TimeAgo { get; set; }
        public string Icon { get; set; }
    }

    public class ArInteractionsDto
    {
        public int TotalInteractions { get; set; }
        public double WeeklyGrowth { get; set; }
        public List<ArInteractionDetailDto> RecentInteractions { get; set; }
    }

    public class ArInteractionDetailDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime InteractionTime { get; set; }
        public string DeviceType { get; set; }
    }
}