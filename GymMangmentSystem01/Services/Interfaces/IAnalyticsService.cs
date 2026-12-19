using GymMangmentSystem01.ViewModels;

namespace GymMangmentSystem01.Services.Interfaces
{
    public interface IAnalyticsService
    {
        public Task<AnalyticsViewModel> GetAnalyticsDataAsync ( CancellationToken ct = default );
    }
}
