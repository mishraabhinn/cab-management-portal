
using System;
using CabManagementApp.Domain;
using CabManagementApp.Services;

class Program
{
	static void Main(string[] args)
	{
		var cabService = new CabService();
		var analyticsService = new AnalyticsService(cabService);
		while (true)
		{
			Console.WriteLine("\nCab Management Portal");
			Console.WriteLine("1. Onboard City");
			Console.WriteLine("2. Register Cab");
			Console.WriteLine("3. Change Cab City");
			Console.WriteLine("4. Change Cab State");
			Console.WriteLine("5. Book Cab");
			Console.WriteLine("6. Cab Idle Time");
			Console.WriteLine("7. Cab History");
			Console.WriteLine("8. High Demand Cities");
			Console.WriteLine("9. List Cabs");
			Console.WriteLine("0. Exit");
			Console.Write("Select option: ");
			var input = Console.ReadLine();
			try
			{
				switch (input)
				{
					case "1":
						Console.Write("City Id: ");
						int cityId = int.Parse(Console.ReadLine());
						Console.Write("City Name: ");
						string cityName = Console.ReadLine();
						cabService.OnboardCity(cityId, cityName);
						Console.WriteLine("City onboarded.");
						break;
					case "2":
						Console.Write("Cab Id (guid): ");
						Guid cabId = Guid.Parse(Console.ReadLine());
						Console.Write("City Id: ");
						int regCityId = int.Parse(Console.ReadLine());
						cabService.RegisterCab(cabId, regCityId);
						Console.WriteLine("Cab registered.");
						break;
					case "3":
						Console.Write("Cab Id (guid): ");
						Guid moveCabId = Guid.Parse(Console.ReadLine());
						Console.Write("New City Id: ");
						int newCityId = int.Parse(Console.ReadLine());
						cabService.ChangeCabCity(moveCabId, newCityId);
						Console.WriteLine("Cab city changed.");
						break;
					case "4":
						Console.Write("Cab Id (guid): ");
						Guid stateCabId = Guid.Parse(Console.ReadLine());
						Console.Write("New State (Idle/OnTrip): ");
						string stateStr = Console.ReadLine();
						CabState newState = (CabState)Enum.Parse(typeof(CabState), stateStr, true);
						cabService.ChangeCabState(stateCabId, newState);
						Console.WriteLine("Cab state changed.");
						break;
					case "5":
						Console.Write("City Id: ");
						int bookCityId = int.Parse(Console.ReadLine());
						var bookedCab = cabService.BookCab(bookCityId);
						if (bookedCab != null)
							Console.WriteLine($"Cab {bookedCab.Id} booked.");
						else
							Console.WriteLine("No cabs available.");
						break;
					case "6":
						Console.Write("Cab Id (guid): ");
						Guid idleCabId = Guid.Parse(Console.ReadLine());
						Console.Write("From (yyyy-MM-dd): ");
						DateTime from = DateTime.Parse(Console.ReadLine());
						Console.Write("To (yyyy-MM-dd): ");
						DateTime to = DateTime.Parse(Console.ReadLine());
						var idleTime = analyticsService.GetCabIdleTime(idleCabId, from, to);
						Console.WriteLine($"Idle time: {idleTime.TotalMinutes} minutes");
						break;
					case "7":
						Console.Write("Cab Id (guid): ");
						Guid histCabId = Guid.Parse(Console.ReadLine());
						var history = analyticsService.GetCabHistory(histCabId);
						foreach (var entry in history)
						{
							Console.WriteLine($"{entry.Timestamp:u} - {entry.State} - City: {entry.CityId}");
						}
						break;
					case "8":
						Console.Write("From (yyyy-MM-dd): ");
						DateTime dFrom = DateTime.Parse(Console.ReadLine());
						Console.Write("To (yyyy-MM-dd): ");
						DateTime dTo = DateTime.Parse(Console.ReadLine());
						var demand = analyticsService.GetHighDemandCities(dFrom, dTo);
						foreach (var (city, count) in demand)
						{
							Console.WriteLine($"{city.Name} (Id: {city.Id}) - {count} bookings");
						}
						break;
					case "9":
						foreach (var cab in cabService.Cabs)
						{
							Console.WriteLine($"Cab {cab.Id} - State: {cab.State} - City: {cab.CityId}");
						}
						break;
					case "0":
						return;
					default:
						Console.WriteLine("Invalid option.");
						break;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
			}
		}
	}
}
