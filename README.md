# Cab Management Portal

A .NET console application for inter-city cab management and booking, designed for admin and analytics use.

## Features
- Register cabs and onboard cities
- Change cab city/location and state (IDLE, ON_TRIP)
- Book cabs based on idle time and random tie-breaker
- Track cab state history and idle time analytics
- Find high-demand cities and peak demand times
- Console interface for all admin actions
- Fully unit-tested core logic

## Getting Started

### Prerequisites
- .NET 7 or later (tested on .NET 9)
- Visual Studio Code (recommended)

### Setup
1. Clone or download this repository.
2. Restore dependencies:
   ```sh
   dotnet restore
   ```
3. Build the solution:
   ```sh
   dotnet build
   ```
4. Run the console app:
   ```sh
   dotnet run --project CabManagementApp/CabManagementApp.csproj
   ```
5. Run all tests:
   ```sh
   dotnet test
   ```

## Project Structure
- `CabManagementApp/Domain/` - Core domain models (Cab, City, CabState, etc.)
- `CabManagementApp/Services/` - Business logic and analytics
- `CabManagementApp/Program.cs` - Console interface
- `CabManagementApp.Tests/` - Unit tests

## Design Notes
- Extensible state machine for cab states
- Analytics for idle time and demand
- Booking strategy prioritizes longest idle cab
- All business logic is unit tested


## CI/CD & Security Automation

This project uses GitHub Actions for continuous integration and security:

- **Build & Test:** On every push and pull request, the solution is built and all unit tests are run automatically.
- **CodeQL Security Scanning:** Automated static analysis for code security vulnerabilities.
- **Dependabot:** Automated NuGet dependency updates with pull requests for outdated or vulnerable packages.

All workflows are defined in `.github/workflows/` and `.github/dependabot.yml`.

## Author
- Abhinn Mishra

---

For any questions or improvements, feel free to reach out!
