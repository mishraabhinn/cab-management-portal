using System;
using CabManagementApp.Domain;
using CabManagementApp.Services;
using Xunit;

namespace CabManagementApp.Tests
{
    public class AnalyticsServiceTests
    {
        [Fact]
        public void GetCabIdleTime_ShouldReturnCorrectIdleTime()
        {
            var cabService = new CabService();
            cabService.OnboardCity(1, "TestCity");
            var cabId = Guid.NewGuid();
            cabService.RegisterCab(cabId, 1);
            var cab = cabService.Cabs[0];
            if (cab.History.Entries is System.Collections.Generic.List<CabHistoryEntry> entries)
                entries.Clear();
            var now = DateTime.UtcNow;
            cab.History.AddEntry(CabState.Idle, now.AddMinutes(-30), 1);
            cab.History.AddEntry(CabState.OnTrip, now.AddMinutes(-10), 1);
            cab.History.AddEntry(CabState.Idle, now.AddMinutes(-5), 1);
            cab.History.AddEntry(CabState.OnTrip, now, 1);
            var analytics = new AnalyticsService(cabService);
            var idleTime = analytics.GetCabIdleTime(cabId, now.AddMinutes(-40), now);
            Assert.Equal(TimeSpan.FromMinutes(25), idleTime);
        }

        [Fact]
        public void GetHighDemandCities_ShouldReturnMostBookedCity()
        {
            var cabService = new CabService();
            cabService.OnboardCity(1, "A");
            cabService.OnboardCity(2, "B");
            var cabId = Guid.NewGuid();
            cabService.RegisterCab(cabId, 1);
            var cab = cabService.Cabs[0];
            var now = DateTime.UtcNow;
            cab.History.AddEntry(CabState.OnTrip, now.AddMinutes(-10), 1);
            cab.History.AddEntry(CabState.OnTrip, now.AddMinutes(-5), 2);
            var analytics = new AnalyticsService(cabService);
            var result = analytics.GetHighDemandCities(now.AddMinutes(-20), now);
            Assert.Equal(2, result.Count);
            Assert.Equal("A", result[0].city.Name);
            Assert.Equal("B", result[1].city.Name);
        }
    }
}
