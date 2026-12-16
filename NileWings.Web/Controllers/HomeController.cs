using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NileWings.Web.Data;
using NileWings.Web.Models;

namespace NileWings.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var rows = new List<(string Table, int Rows)>();
        string? error = null;

        try
        {
            rows.Add(("Airports", await _db.Airports.CountAsync()));
            rows.Add(("Routes", await _db.Routes.CountAsync()));
            rows.Add(("PricingRules", await _db.PricingRules.CountAsync()));
            rows.Add(("Aircraft", await _db.Aircraft.CountAsync()));
            rows.Add(("Seats", await _db.Seats.CountAsync()));
            rows.Add(("Flights", await _db.Flights.CountAsync()));
            rows.Add(("FlightSeats", await _db.FlightSeats.CountAsync()));
            rows.Add(("Bookings", await _db.Bookings.CountAsync()));
            rows.Add(("Passengers", await _db.Passengers.CountAsync()));
            rows.Add(("Tickets", await _db.Tickets.CountAsync()));
            rows.Add(("Payments", await _db.Payments.CountAsync()));
            rows.Add(("LoyaltyTiers", await _db.LoyaltyTiers.CountAsync()));
            rows.Add(("LoyaltyAccounts", await _db.LoyaltyAccounts.CountAsync()));
            rows.Add(("PointTransactions", await _db.PointTransactions.CountAsync()));
            rows.Add(("AspNetUsers", await _db.Users.CountAsync()));
            rows.Add(("AspNetRoles", await _db.Roles.CountAsync()));
        }
        catch (Exception ex)
        {
            error = ex.Message;
        }

        ViewBag.Rows = rows;
        ViewBag.Error = error;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
