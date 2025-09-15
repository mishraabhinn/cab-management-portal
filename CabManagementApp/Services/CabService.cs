using System;
using System.Collections.Generic;
using System.Linq;
using CabManagementApp.Domain;

namespace CabManagementApp.Services
{
    /// <summary>
    /// Provides core cab management operations: registration, city onboarding, state/location changes, and booking.
    /// </summary>
    public class CabService
    {
        private readonly List<Cab> _cabs = new();
        private readonly List<City> _cities = new();
        private readonly Random _random = new();

        public IReadOnlyList<Cab> Cabs => _cabs;
        public IReadOnlyList<City> Cities => _cities;

    /// <summary>
    /// Registers a new cab in a city.
    /// </summary>
        public void RegisterCab(Guid cabId, int cityId)
        {
            if (_cabs.Any(c => c.Id == cabId))
                throw new InvalidOperationException("Cab already registered.");
            if (!_cities.Any(c => c.Id == cityId))
                throw new InvalidOperationException("City not found.");
            var cab = new Cab(cabId, CabState.Idle, cityId);
            _cabs.Add(cab);
        }

    /// <summary>
    /// Onboards a new city for cab services.
    /// </summary>
        public void OnboardCity(int cityId, string name)
        {
            if (_cities.Any(c => c.Id == cityId))
                throw new InvalidOperationException("City already onboarded.");
            _cities.Add(new City(cityId, name));
        }

    /// <summary>
    /// Changes the city/location of a cab.
    /// </summary>
        public void ChangeCabCity(Guid cabId, int newCityId)
        {
            var cab = _cabs.FirstOrDefault(c => c.Id == cabId);
            if (cab == null) throw new InvalidOperationException("Cab not found.");
            if (!_cities.Any(c => c.Id == newCityId)) throw new InvalidOperationException("City not found.");
            cab.CityId = newCityId;
            cab.History.AddEntry(cab.State, DateTime.UtcNow, newCityId);
        }

    /// <summary>
    /// Changes the state of a cab (IDLE, ON_TRIP, etc.).
    /// </summary>
        public void ChangeCabState(Guid cabId, CabState newState, int? newCityId = null)
        {
            var cab = _cabs.FirstOrDefault(c => c.Id == cabId);
            if (cab == null) throw new InvalidOperationException("Cab not found.");
            CabStateMachine.ChangeState(cab, newState, newCityId);
        }

    /// <summary>
    /// Books an available cab in a city, prioritizing the most idle cab.
    /// </summary>
        public Cab BookCab(int cityId)
        {
            var availableCabs = _cabs.Where(c => c.State == CabState.Idle && c.CityId == cityId).ToList();
            if (!availableCabs.Any()) return null;
            // Find cab with max idle time (since last state change)
            var maxIdle = availableCabs.Max(c => (DateTime.UtcNow - c.LastStateChange));
            var mostIdleCabs = availableCabs.Where(c => (DateTime.UtcNow - c.LastStateChange) == maxIdle).ToList();
            if (mostIdleCabs.Count == 0) return null;
            var selectedCab = mostIdleCabs.Count == 1 ? mostIdleCabs[0] : mostIdleCabs[_random.Next(mostIdleCabs.Count)];
            ChangeCabState(selectedCab.Id, CabState.OnTrip, null);
            return selectedCab;
        }
    }
}
