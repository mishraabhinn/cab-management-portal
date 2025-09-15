using System;
using CabManagementApp.Domain;

namespace CabManagementApp.Domain
{
    /// <summary>
    /// Provides state transition logic for cabs (state machine).
    /// </summary>
    public static class CabStateMachine
    {
    /// <summary>
    /// Determines if a cab can transition from one state to another.
    /// </summary>
        public static bool CanTransition(CabState from, CabState to)
        {
            // Only allow IDLE <-> ON_TRIP transitions for now
            if (from == CabState.Idle && to == CabState.OnTrip) return true;
            if (from == CabState.OnTrip && to == CabState.Idle) return true;
            return false;
        }

    /// <summary>
    /// Changes the state of a cab and updates its history.
    /// </summary>
        public static void ChangeState(Cab cab, CabState newState, int? newCityId = null)
        {
            if (!CanTransition(cab.State, newState))
                throw new InvalidOperationException($"Invalid state transition from {cab.State} to {newState}");

            // Update idle time if going from IDLE to ON_TRIP
            if (cab.State == CabState.Idle && newState == CabState.OnTrip)
            {
                cab.TotalIdleTime += DateTime.UtcNow - cab.LastStateChange;
            }

            cab.State = newState;
            cab.LastStateChange = DateTime.UtcNow;
            cab.CityId = newCityId;
            cab.History.AddEntry(newState, cab.LastStateChange, newCityId);
        }
    }
}
