using System;
using CabManagementApp.Domain;
using CabManagementApp.Services;
using Xunit;

namespace CabManagementApp.Tests
{
    public class CabServiceTests
    {
        [Fact]
        public void RegisterCab_ShouldAddCab()
        {
            var service = new CabService();
            service.OnboardCity(1, "TestCity");
            var cabId = Guid.NewGuid();
            service.RegisterCab(cabId, 1);
            Assert.Single(service.Cabs);
            Assert.Equal(cabId, service.Cabs[0].Id);
        }


        [Fact]
        public void BookCab_ShouldReturnNullIfNoIdleCabs()
        {
            var service = new CabService();
            service.OnboardCity(1, "TestCity");
            var cabId = Guid.NewGuid();
            service.RegisterCab(cabId, 1);
            service.ChangeCabState(cabId, CabState.OnTrip);
            var booked = service.BookCab(1);
            Assert.Null(booked);
        }

        [Fact]
        public void RegisterCab_ShouldThrowIfCityNotFound()
        {
            var service = new CabService();
            var cabId = Guid.NewGuid();
            Assert.Throws<InvalidOperationException>(() => service.RegisterCab(cabId, 99));
        }

        [Fact]
        public void ChangeCabState_ShouldUpdateState()
        {
            var service = new CabService();
            service.OnboardCity(1, "TestCity");
            var cabId = Guid.NewGuid();
            service.RegisterCab(cabId, 1);
            service.ChangeCabState(cabId, CabState.OnTrip);
            Assert.Equal(CabState.OnTrip, service.Cabs[0].State);
        }

                [Fact]
        public void OnboardCity_ShouldAddCity()
        {
            var service = new CabService();
            service.OnboardCity(42, "Delhi");
            Assert.Single(service.Cities);
            Assert.Equal("Delhi", service.Cities[0].Name);
        }

        [Fact]
        public void ChangeCabCity_ShouldUpdateCityId()
        {
            var service = new CabService();
            service.OnboardCity(1, "A");
            service.OnboardCity(2, "B");
            var cabId = Guid.NewGuid();
            service.RegisterCab(cabId, 1);
            service.ChangeCabCity(cabId, 2);
            Assert.Equal(2, service.Cabs[0].CityId);
        }

        [Fact]
        public void ChangeCabState_ShouldRecordHistory()
        {
            var service = new CabService();
            service.OnboardCity(1, "A");
            var cabId = Guid.NewGuid();
            service.RegisterCab(cabId, 1);
            service.ChangeCabState(cabId, CabState.OnTrip);
            service.ChangeCabState(cabId, CabState.Idle, 1);
            var entries = service.Cabs[0].History.Entries;
            Assert.True(entries.Count >= 3); // initial + 2 changes
            Assert.Equal(CabState.Idle, entries[^1].State);
        }
    }
}
