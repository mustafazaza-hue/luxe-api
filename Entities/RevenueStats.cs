namespace Luxe.Api.Entities
{
    public class RevenueStats
    {
        public int Id { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int ArSessions { get; set; }
        public decimal ConversionRate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
    }

}
