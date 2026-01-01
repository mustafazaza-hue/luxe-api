namespace Luxe.Api.Entities
{
    public class TrafficSource
    {
        public int Id { get; set; }
        public string SourceName { get; set; } // Organic Search / Paid Ads / etc.
        public decimal SessionsPercent { get; set; }
        public decimal RevenuePercent { get; set; }
    }

}
