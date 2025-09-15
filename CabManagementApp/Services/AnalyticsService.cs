using System;
using System.Collections.Generic;
using System.Linq;
using CabManagementApp.Domain;

namespace CabManagementApp.Services
{
    /// <summary>
    /// Provides analytics and insights for cab operations (idle time, history, demand).
    /// </summary>
    public class AnalyticsService
    {
        private readonly CabService _cabService;
        public AnalyticsService(CabService cabService)
        {
            _cabService = cabService;
        }

        // Get total idle time for a cab in a given duration
    /// <summary>
    /// Gets the total idle time for a cab in a given duration.
    /// </summary>
        public TimeSpan GetCabIdleTime(Guid cabId, DateTime from, DateTime to)
        {
            var cab = _cabService.Cabs.FirstOrDefault(c => c.Id == cabId);
            if (cab == null) throw new InvalidOperationException("Cab not found.");
            var history = cab.History.Entries.OrderBy(h => h.Timestamp).ToList();
            TimeSpan idleTime = TimeSpan.Zero;
            DateTime? idleStart = null;
            foreach (var entry in history)
            {
                if (entry.Timestamp < from) continue;
                if (entry.Timestamp > to) break;
                if (entry.State == CabState.Idle)
                {
                    idleStart = entry.Timestamp;
                }
                else if (entry.State == CabState.OnTrip && idleStart.HasValue)
                {
                    idleTime += entry.Timestamp - idleStart.Value;
                    idleStart = null;
                }
            }
            // If cab is still idle at the end of the range
            if (idleStart.HasValue)
            {
                idleTime += to - idleStart.Value;
            }
            return idleTime;
        }

        // Get cab history
    /// <summary>
    /// Gets the full state history for a cab.
    /// </summary>
        public List<CabHistoryEntry> GetCabHistory(Guid cabId)
        {
            var cab = _cabService.Cabs.FirstOrDefault(c => c.Id == cabId);
            if (cab == null) throw new InvalidOperationException("Cab not found.");
            return cab.History.Entries.OrderBy(h => h.Timestamp).ToList();
        }

        // Find cities with highest demand (most bookings) in a given period
    /// <summary>
    /// Finds cities with the highest cab demand in a given period.
    /// </summary>
        public List<(City city, int bookings)> GetHighDemandCities(DateTime from, DateTime to)
        {
            var cityBookingCounts = new Dictionary<int, int>();
            foreach (var cab in _cabService.Cabs)
            {
                foreach (var entry in cab.History.Entries)
                {
                    if (entry.State == CabState.OnTrip && entry.Timestamp >= from && entry.Timestamp <= to && entry.CityId.HasValue)
                    {
                        if (!cityBookingCounts.ContainsKey(entry.CityId.Value))
                            cityBookingCounts[entry.CityId.Value] = 0;
                        cityBookingCounts[entry.CityId.Value]++;
                    }
                }
            }
            var result = cityBookingCounts.OrderByDescending(kv => kv.Value)
                .Select(kv => (_cabService.Cities.First(c => c.Id == kv.Key), kv.Value)).ToList();
            return result;
        }
    }
}
