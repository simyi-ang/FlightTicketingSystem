using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace FlightTicketingSystem.Controllers;

public class AccountController(FlightTicketingDBDB db,
                               IWebHostEnvironment en,
                               Helper hp) : Controller
{
    // Get Account Login
    public IActionResult Login()
    {
        return View();
    }

    // Get: Account Register (Passenger)
    public IActionResult Register()
    {
        return View();
    }

    // Post: Account Regester (Passenger)

}
