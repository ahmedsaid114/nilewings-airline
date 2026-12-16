using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NileWings.Web.Models;
using Route = NileWings.Web.Models.Route;

namespace NileWings.Web.Data;

/// <summary>
/// The database context. It inherits from IdentityDbContext so the seven Identity tables
/// (users, roles, user-roles, claims, tokens, logins) are created next to the project tables.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Project tables (14)
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<PricingRule> PricingRules => Set<PricingRule>();
    public DbSet<Aircraft> Aircraft => Set<Aircraft>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<FlightSeat> FlightSeats => Set<FlightSeat>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Passenger> Passengers => Set<Passenger>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<LoyaltyTier> LoyaltyTiers => Set<LoyaltyTier>();
    public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ---------------- Airport
        builder.Entity<Airport>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).IsFixedLength();
            e.HasMany(x => x.OriginRoutes).WithOne(x => x.OriginAirport!)
                .HasForeignKey(x => x.OriginAirportId).OnDelete(DeleteBehavior.NoAction);
            e.HasMany(x => x.DestinationRoutes).WithOne(x => x.DestinationAirport!)
                .HasForeignKey(x => x.DestinationAirportId).OnDelete(DeleteBehavior.NoAction);
        });

        // ---------------- Route
        builder.Entity<Route>(e =>
        {
            e.HasIndex(x => new { x.OriginAirportId, x.DestinationAirportId }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_Route_DifferentAirports",
                "[OriginAirportId] <> [DestinationAirportId]"));
            e.HasMany(x => x.PricingRules).WithOne(x => x.Route!)
                .HasForeignKey(x => x.RouteId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------------- PricingRule
        builder.Entity<PricingRule>(e =>
        {
            e.HasIndex(x => new { x.RouteId, x.CabinClass }).IsUnique();
            e.Property(x => x.RatePerKm).HasPrecision(8, 4);
            e.Property(x => x.BaseFee).HasPrecision(18, 2);
            e.Property(x => x.MinFare).HasPrecision(18, 2);
        });

        // ---------------- Aircraft
        builder.Entity<Aircraft>(e =>
        {
            e.HasIndex(x => x.TailNumber).IsUnique();
            e.HasMany(x => x.Seats).WithOne(x => x.Aircraft!)
                .HasForeignKey(x => x.AircraftId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Flights).WithOne(x => x.Aircraft!)
                .HasForeignKey(x => x.AircraftId).OnDelete(DeleteBehavior.NoAction);
        });

        // ---------------- Seat
        builder.Entity<Seat>(e =>
        {
            e.HasIndex(x => new { x.AircraftId, x.SeatNumber }).IsUnique();
        });

        // ---------------- Flight
        builder.Entity<Flight>(e =>
        {
            e.HasIndex(x => new { x.FlightNumber, x.DepartureUtc }).IsUnique();
            e.HasIndex(x => new { x.RouteId, x.DepartureUtc });
            e.HasOne(x => x.Route).WithMany(x => x.Flights)
                .HasForeignKey(x => x.RouteId).OnDelete(DeleteBehavior.NoAction);
            e.HasMany(x => x.FlightSeats).WithOne(x => x.Flight!)
                .HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Bookings).WithOne(x => x.Flight!)
                .HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.NoAction);
            e.HasMany(x => x.Tickets).WithOne(x => x.Flight!)
                .HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.NoAction);
        });

        // ---------------- FlightSeat
        builder.Entity<FlightSeat>(e =>
        {
            e.HasIndex(x => new { x.FlightId, x.SeatId }).IsUnique();
            e.HasIndex(x => new { x.FlightId, x.Status });
            e.HasOne(x => x.Seat).WithMany(x => x.FlightSeats)
                .HasForeignKey(x => x.SeatId).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.RowVersion).IsRowVersion();
        });

        // ---------------- Booking
        builder.Entity<Booking>(e =>
        {
            e.HasIndex(x => x.Pnr).IsUnique();
            e.HasIndex(x => x.UserId);
            e.Property(x => x.Pnr).IsFixedLength();
            e.Property(x => x.FareTotal).HasPrecision(18, 2);
            e.Property(x => x.TaxTotal).HasPrecision(18, 2);
            e.Property(x => x.PointsDiscount).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.User).WithMany(x => x.Bookings)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
            e.HasMany(x => x.Passengers).WithOne(x => x.Booking!)
                .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Tickets).WithOne(x => x.Booking!)
                .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Payments).WithOne(x => x.Booking!)
                .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.PointTransactions).WithOne(x => x.Booking!)
                .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.SetNull);
        });

        // ---------------- Passenger
        builder.Entity<Passenger>(e =>
        {
            e.HasMany(x => x.Tickets).WithOne(x => x.Passenger!)
                .HasForeignKey(x => x.PassengerId).OnDelete(DeleteBehavior.NoAction);
        });

        // ---------------- Ticket
        builder.Entity<Ticket>(e =>
        {
            e.HasIndex(x => x.TicketNumber).IsUnique();
            e.HasIndex(x => x.FlightSeatId).IsUnique().HasFilter("[FlightSeatId] IS NOT NULL");
            e.Property(x => x.FareAmount).HasPrecision(18, 2);
            e.Property(x => x.TaxAmount).HasPrecision(18, 2);
            e.HasOne(x => x.FlightSeat).WithOne(x => x.Ticket)
                .HasForeignKey<Ticket>(x => x.FlightSeatId).OnDelete(DeleteBehavior.NoAction);
        });

        // ---------------- Payment
        builder.Entity<Payment>(e =>
        {
            e.HasIndex(x => x.IdempotencyKey).IsUnique().HasFilter("[IdempotencyKey] IS NOT NULL");
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.RefundedAmount).HasPrecision(18, 2);
            e.Property(x => x.Currency).IsFixedLength();
        });

        // ---------------- Loyalty
        builder.Entity<LoyaltyTier>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.EarnMultiplier).HasPrecision(4, 2);
        });

        builder.Entity<LoyaltyAccount>(e =>
        {
            e.HasIndex(x => x.UserId).IsUnique();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.User).WithOne(x => x.LoyaltyAccount)
                .HasForeignKey<LoyaltyAccount>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Tier).WithMany(x => x.Accounts)
                .HasForeignKey(x => x.TierId).OnDelete(DeleteBehavior.NoAction);
            e.HasMany(x => x.Transactions).WithOne(x => x.LoyaltyAccount!)
                .HasForeignKey(x => x.LoyaltyAccountId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PointTransaction>(e =>
        {
            e.HasIndex(x => new { x.LoyaltyAccountId, x.CreatedAt });
        });
    }
}
