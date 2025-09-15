using System;
using System.Collections.Generic;

namespace CabManagementApp.Domain
{

    /// <summary>
    /// Represents a cab in the system, including its state and location.
    /// </summary>
    public class Cab
    {
        public Guid Id { get; set; }
        public CabState State { get; set; }
        public int? CityId { get; set; }
        public DateTime LastStateChange { get; set; }
        public TimeSpan TotalIdleTime { get; set; } = TimeSpan.Zero;
        public CabHistory History { get; } = new CabHistory();

        public Cab(Guid id, CabState state, int? cityId)
        {
            Id = id;
            State = state;
            CityId = cityId;
            LastStateChange = DateTime.UtcNow;
            History.AddEntry(state, LastStateChange, cityId);
        }
    }
}
