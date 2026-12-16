using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NileWings.Web.Models;
using Route = NileWings.Web.Models.Route;

namespace NileWings.Web.Data;

/// <summary>
/// Fills the database with the three roles, one account per role, the loyalty tiers,
/// and a small set of demo flights so the tables are not empty during the demo.
/// </summary>
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string AgentRole = "BookingAgent";
    public const string CustomerRole = "Customer";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Roles
        foreach (var role in new[] { AdminRole, AgentRole, CustomerRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Accounts, one per role
        await EnsureUserAsync(userManager, "admin@nilewings.local", "Admin@123", "System Admin", AdminRole);
        await EnsureUserAsync(userManager, "agent@nilewings.local", "Agent@123", "Booking Agent", AgentRole);
        var customer = await EnsureUserAsync(userManager, "customer@nilewings.local", "Customer@123", "Test Customer", CustomerRole);

        // 3. Loyalty tiers
        if (!await context.LoyaltyTiers.AnyAsync())
        {
            context.LoyaltyTiers.AddRange(
                new LoyaltyTier { Name = "Blue", MinLifetimePoints = 0, EarnMultiplier = 1.00m, FreeBaggageKg = 23, PerksEn = "Standard", PerksAr = "عادي" },
                new LoyaltyTier { Name = "Silver", MinLifetimePoints = 5000, EarnMultiplier = 1.25m, FreeBaggageKg = 30, PerksEn = "Extra baggage", PerksAr = "وزن زيادة" },
                new LoyaltyTier { Name = "Gold", MinLifetimePoints = 15000, EarnMultiplier = 1.50m, FreeBaggageKg = 40, PerksEn = "Priority boarding", PerksAr = "أولوية الصعود" });
            await context.SaveChangesAsync();
        }

        // 4. A loyalty account for the test customer
        if (customer is not null && !await context.LoyaltyAccounts.AnyAsync(a => a.UserId == customer.Id))
        {
            var blue = await context.LoyaltyTiers.FirstAsync(t => t.Name == "Blue");
            context.LoyaltyAccounts.Add(new LoyaltyAccount
            {
                UserId = customer.Id,
                TierId = blue.Id,
                PointsBalance = 0,
                LifetimePoints = 0,
                MemberSince = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }

        // 5. Demo network: airports, routes, pricing, one aircraft with seats, flights with seat inventory
        if (!await context.Airports.AnyAsync())
        {
            var cai = new Airport { Code = "CAI", Name = "Cairo International", City = "Cairo", Country = "Egypt", Latitude = 30.1219, Longitude = 31.4056 };
            var hbe = new Airport { Code = "HBE", Name = "Borg El Arab", City = "Alexandria", Country = "Egypt", Latitude = 30.9177, Longitude = 29.6964 };
            var hrg = new Airport { Code = "HRG", Name = "Hurghada International", City = "Hurghada", Country = "Egypt", Latitude = 27.1783, Longitude = 33.7994 };
            context.Airports.AddRange(cai, hbe, hrg);
            await context.SaveChangesAsync();

            var routes = new[]
            {
                new Route { OriginAirportId = cai.Id, DestinationAirportId = hbe.Id, DistanceKm = 186, EstimatedDurationMin = 55 },
                new Route { OriginAirportId = hbe.Id, DestinationAirportId = cai.Id, DistanceKm = 186, EstimatedDurationMin = 55 },
                new Route { OriginAirportId = cai.Id, DestinationAirportId = hrg.Id, DistanceKm = 400, EstimatedDurationMin = 75 },
                new Route { OriginAirportId = hrg.Id, DestinationAirportId = cai.Id, DistanceKm = 400, EstimatedDurationMin = 75 }
            };
            context.Routes.AddRange(routes);
            await context.SaveChangesAsync();

            foreach (var route in routes)
            {
                context.PricingRules.AddRange(
                    new PricingRule { RouteId = route.Id, CabinClass = CabinClass.Economy, RatePerKm = 2.5000m, BaseFee = 150m, MinFare = 600m, EffectiveFrom = new DateOnly(2026, 1, 1) },
                    new PricingRule { RouteId = route.Id, CabinClass = CabinClass.Business, RatePerKm = 5.0000m, BaseFee = 400m, MinFare = 1800m, EffectiveFrom = new DateOnly(2026, 1, 1) });
            }

            var aircraft = new Aircraft { TailNumber = "SU-NWA", Model = "Airbus A320-200", EconomySeats = 162, BusinessSeats = 0 };
            context.Aircraft.Add(aircraft);
            await context.SaveChangesAsync();

            var seats = new List<Seat>();
            for (var row = 1; row <= 27; row++)
            {
                foreach (var col in new[] { "A", "B", "C", "D", "E", "F" })
                {
                    seats.Add(new Seat
                    {
                        AircraftId = aircraft.Id,
                        SeatNumber = $"{row}{col}",
                        RowNumber = row,
                        ColumnLetter = col,
                        CabinClass = CabinClass.Economy,
                        IsWindow = col is "A" or "F",
                        IsAisle = col is "C" or "D",
                        IsExitRow = row is 1 or 12 or 13
                    });
                }
            }
            context.Seats.AddRange(seats);
            await context.SaveChangesAsync();

            var day = DateTime.UtcNow.Date.AddDays(1);
            var flightNo = 101;
            foreach (var route in routes)
            {
                var departure = day.AddHours(8);
                var flight = new Flight
                {
                    FlightNumber = $"NW{flightNo++}",
                    RouteId = route.Id,
                    AircraftId = aircraft.Id,
                    DepartureUtc = departure,
                    ArrivalUtc = departure.AddMinutes(route.EstimatedDurationMin),
                    Gate = "A1",
                    Status = FlightStatus.Scheduled
                };
                context.Flights.Add(flight);
                await context.SaveChangesAsync();

                context.FlightSeats.AddRange(seats.Select(s => new FlightSeat
                {
                    FlightId = flight.Id,
                    SeatId = s.Id,
                    Status = SeatStatus.Available
                }));
                await context.SaveChangesAsync();
            }
        }
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> userManager, string email, string password, string fullName, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create {email}: {string.Join("; ", created.Errors.Select(e => e.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}
