using MVC_GymManagement.ViewModels.Analytics;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
