namespace Luxe.Api.Entities
{
    public class ArUsageStats
    {
        public int Id { get; set; }
        public decimal ArToPurchasePercent { get; set; }
        public TimeSpan AvgSessionTime { get; set; }
        public decimal ReturnRate { get; set; }
        public int IOSUsersPercent { get; set; }
        public int AndroidUsersPercent { get; set; }
    }

}
