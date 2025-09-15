using System;

namespace CabManagementApp.Domain
{
    /// <summary>
    /// Represents a single entry in a cab's state history.
    /// </summary>
    public class CabHistoryEntry
    {
        public CabState State { get; set; }
        public DateTime Timestamp { get; set; }
        public int? CityId { get; set; }
    }
}
