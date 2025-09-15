using System;
using System.Collections.Generic;

namespace CabManagementApp.Domain
{
    /// <summary>
    /// Manages the state history for a cab.
    /// </summary>
    public class CabHistory
    {
        private readonly List<CabHistoryEntry> _entries = new();
        public IReadOnlyList<CabHistoryEntry> Entries => _entries;

        public void AddEntry(CabState state, DateTime timestamp, int? cityId)
        {
            _entries.Add(new CabHistoryEntry { State = state, Timestamp = timestamp, CityId = cityId });
        }
    }
}
