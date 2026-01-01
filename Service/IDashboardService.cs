using Luxe.Api.DTOs;

namespace Luxe.Api.Services
{
    public interface IDashboardService
    {
        Task<DashboardOverviewDto> GetDashboardOverviewAsync();
        Task<SalesOverviewDto> GetSalesOverviewAsync();
        Task<List<DailyVisitorDto>> GetDailyVisitorsAsync(DateTime? startDate, DateTime? endDate);
        Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int top);
        Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int count);
        Task<ArInteractionsDto> GetArInteractionsStatsAsync();
    }

    // في نفس الملف Services/IDashboardService.cs - أضف في النهاية:

    public class DashboardService : IDashboardService
    {
        public Task<DashboardOverviewDto> GetDashboardOverviewAsync() 
            => Task.FromResult(new DashboardOverviewDto());

        public Task<SalesOverviewDto> GetSalesOverviewAsync() 
            => Task.FromResult(new SalesOverviewDto());

        public Task<List<DailyVisitorDto>> GetDailyVisitorsAsync(DateTime? startDate, DateTime? endDate) 
            => Task.FromResult(new List<DailyVisitorDto>());

        public Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int top) 
            => Task.FromResult(new List<BestSellingProductDto>());

        public Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int count) 
            => Task.FromResult(new List<RecentActivityDto>());

        public Task<ArInteractionsDto> GetArInteractionsStatsAsync() 
            => Task.FromResult(new ArInteractionsDto());
    }

    public class DailyVisitorDto
    {
    }
}