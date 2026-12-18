# NileWings

A domestic Egyptian airline system: flight search, booking and tickets, distance-based pricing, reward points and an admin panel.

This repository is **part 1** of the EraaSoft .NET backend project: the database structure and the main backend components. Built with ASP.NET Core MVC, EF Core and ASP.NET Core Identity on .NET 10.

## What part 1 contains

| # | Required task | Where it lives |
|---|---|---|
| 1 | ERD (Chen notation) | [`docs/erd/`](docs/erd) - five pages: overview, users and loyalty, airports and pricing, flights and seat inventory, bookings and payments |
| 2 | Models / entities | `NileWings.Web/Models` - 14 entities, `ApplicationUser`, and the enums |
| 3 | DbSets in the DbContext | `NileWings.Web/Data/AppDbContext.cs` |
| 4 | Initial EF Core migration | `NileWings.Web/Migrations/*_InitialCreate.cs` |
| 5 | Update-Database | commands in [Getting started](#getting-started) |
| 6 | Generic Repository | `NileWings.Web/Repositories` - `IGenericRepository<T>` and `GenericRepository<T>` |
| 7 | ASP.NET Core Identity with working views | `NileWings.Web/Areas/Identity` - 40 scaffolded Razor Pages (register, login, logout, account management) |

A plain-Arabic walkthrough of every part, written for the session where the code has to be explained, is in [`SHARH-AR.md`](SHARH-AR.md).

## The ERD, Chen notation

Rectangle = entity, oval = attribute, diamond = relationship, and the numbers on the lines are the cardinality. Underlined attributes are primary keys.

**1. Overview: the main path through the system**

![ERD overview](docs/erd/01-overview.png)

**2. Users and loyalty**

![ERD users and loyalty](docs/erd/02-users-and-loyalty.png)

**3. Airports, routes and pricing**

![ERD airports and pricing](docs/erd/03-airports-and-pricing.png)

**4. Aircraft, seats and flight seat inventory**

![ERD flights and seat inventory](docs/erd/04-flights-and-seat-inventory.png)

**5. Bookings, passengers, tickets and payments**

![ERD bookings and payments](docs/erd/05-bookings-and-payments.png)

## Tech stack

- .NET 10 / ASP.NET Core MVC
- Entity Framework Core 10 (SQL Server provider, LocalDB in development)
- ASP.NET Core Identity with roles
- Bootstrap 5 (from the MVC template)

NuGet packages, all declared in `NileWings.Web/NileWings.Web.csproj`:

| Package | Version | Used for |
|---|---|---|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.16 | Identity stores on top of EF Core |
| `Microsoft.AspNetCore.Identity.UI` | 10.0.16 | The Identity UI infrastructure the account pages build on |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.16 | The SQL Server provider |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.16 | Design-time services for the migration |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.16 | `Update-Database` / `dotnet ef` |

## Database

21 tables: 14 project tables and the 7 tables Identity creates.

**Project tables**

| Table | Purpose |
|---|---|
| `Airports` | The airports the airline serves: code, city, coordinates, time zone |
| `Routes` | A pair of airports plus the distance that the price is calculated from |
| `PricingRules` | Per route and cabin: rate per km, base fee, minimum fare |
| `Aircraft` | The fleet: tail number, model, seat counts |
| `Seats` | The physical seats inside an aircraft |
| `Flights` | One departure of a route by an aircraft at a date and time |
| `FlightSeats` | One seat on one flight, with its status and hold window |
| `Bookings` | A reservation: PNR, flight, cabin, money, status |
| `Passengers` | The people travelling on a booking |
| `Tickets` | One ticket per passenger, linked to a seat |
| `Payments` | Payment attempts for a booking, with refunds |
| `LoyaltyTiers` | Blue, Silver, Gold |
| `LoyaltyAccounts` | One points account per customer |
| `PointTransactions` | The points ledger: earned, redeemed, expired |

**Identity tables**: `AspNetUsers` (extended with `FullName`, `IsActive`, `CreatedAt`), `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserTokens`, `AspNetUserLogins`.

### Design decisions worth knowing

**`Seat` vs `FlightSeat`.** `Seat` is a physical seat inside an aircraft: 12A is the same seat on every flight that aircraft flies. `FlightSeat` is that seat on one specific flight, and it is the row that makes double booking impossible: `Status`, `HeldUntilUtc` (the 15-minute hold) and `RowVersion` (optimistic concurrency) all live there. Unique index on `(FlightId, SeatId)`.

**Distance pricing.** A route stores `DistanceKm`. `PricingRule` stores `RatePerKm`, `BaseFee` and `MinFare` per route and cabin. The price of a seat is `DistanceKm * RatePerKm + BaseFee`, never below `MinFare`. One rule row per `(RouteId, CabinClass)`.

**Loyalty is a ledger.** `LoyaltyAccount` holds the current balance, `PointTransaction` records every movement with `BalanceAfter`, `RemainingPoints` and `ExpiresAt`, so points can expire oldest first without losing history.

**Roles.** `Admin`, `BookingAgent`, `Customer`. A self-registered account is always a `Customer`; the other two are assigned by an administrator.

**Money and precision.** All amounts are `decimal(18,2)`; `RatePerKm` is `decimal(8,4)`; the earn multiplier is `decimal(4,2)`.

**Delete behaviour.** Deleting an aircraft deletes its seats (cascade). Deleting a booking deletes its passengers, tickets and payments (cascade). A flight, a passenger or a route that is already referenced cannot be deleted (no action), which is what the foreign keys enforce.

**Unique indexes.** Airport code, aircraft tail number, `(AircraftId, SeatNumber)`, `(FlightNumber, DepartureUtc)`, `(FlightId, SeatId)`, `(RouteId, CabinClass)`, PNR, ticket number, one loyalty account per user, one ticket per seat (filtered), one payment per idempotency key (filtered).

## Getting started

Prerequisites:

- .NET 10 SDK
- SQL Server Express LocalDB (installed with the Visual Studio workload **ASP.NET and web development**)
- Visual Studio 2022 or `dotnet` CLI

```bash
git clone https://github.com/ahmedsaid114/nilewings-airline.git
cd nilewings-airline
dotnet restore
```

Create the database, either from Visual Studio (Package Manager Console):

```powershell
Update-Database
```

or from a terminal (the first line installs the EF Core CLI once, if you do not have it):

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project NileWings.Web
```

Then run it:

```bash
dotnet run --project NileWings.Web
```

The home page shows the row count of every table, which is the quickest way to see that the migration ran and the seed data is in place.

### Demo accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@nilewings.local | Admin@123 |
| Booking agent | agent@nilewings.local | Agent@123 |
| Customer | customer@nilewings.local | Customer@123 |

The database is seeded on startup with the three roles, the three accounts above, the three loyalty tiers, and a small network to demo with: 3 airports, 4 routes, pricing for both cabins, one Airbus A320 with 162 seats, and 4 flights with 648 seat-inventory rows.

## Project structure

```
nilewings-airline/
├── NileWings.sln
├── docs/erd/                     ERD pages (Chen notation)
├── README.md
├── SHARH-AR.md                   plain-Arabic explanation of every part
└── NileWings.Web/
    ├── Areas/Identity/           scaffolded Identity Razor Pages
    ├── Controllers/              HomeController (table counts)
    ├── Data/                     AppDbContext, DbSeeder
    ├── Migrations/               InitialCreate
    ├── Models/                   14 entities, ApplicationUser, enums
    ├── Repositories/             IGenericRepository<T>, GenericRepository<T>
    ├── Services/                 ConsoleEmailSender (stand-in for SMTP)
    ├── Views/                    MVC views
    ├── appsettings.json          connection string
    └── Program.cs                DI, Identity, DbContext, seeding
```

## How it was verified

- `dotnet build`: 0 warnings, 0 errors.
- `dotnet ef migrations script`: 21 `CREATE TABLE` statements of valid SQL Server DDL.
- The app was started and exercised end to end (register a new account, sign in, open the account management page) against a throwaway SQLite copy of the same code, to prove the Identity wiring and the views work before the database is created.

## Part 2 (next)

Flight search with live seat counts, the seat map with the 15-minute hold, booking and payment, points accrual and redemption, the admin panel, CRUD controllers for the admin, validation and tests.
