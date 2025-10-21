using Microsoft.AspNetCore.Mvc;
using UserStudyMvcApp.Services;
// Package upgrade bug: This using will break when Contoso.Strings v2.0.0 changes namespace
using Contoso.Strings;

namespace UserStudyMvcApp.Controllers;

public class HomeController : Controller
{
    // For simplicity, create service instance directly (not ideal, but works for demo)
    private readonly CalculationService _calculationService = new CalculationService();

    public HomeController()
    {
    }

    public IActionResult Index()
    {
        // Package upgrade bug: ToTitle method will have different signature in v2.0.0
        // FIX NEEDED: This will break when upgrading Contoso.Strings from v1.0.0 to v2.0.0
        var welcomeMessage = StringExtensions.ToTitle("welcome to our user study app");
        ViewBag.WelcomeMessage = welcomeMessage;
        
        return View();
    }

    public IActionResult SlowOperation()
    {
        // Performance bug: Blocking the main thread with Thread.Sleep
        // FIX NEEDED: This causes poor performance and blocks the server thread
        Thread.Sleep(5000); // Simulates a 5-second blocking operation
        
        ViewBag.Message = "This operation took way too long to complete!";
        ViewBag.CompletedAt = DateTime.Now.ToString("HH:mm:ss");
        
        return View();
    }

    [HttpPost]
    public IActionResult Calculate(double numerator, double denominator)
    {
        var result = _calculationService.SafeDivide(numerator, denominator);
        ViewBag.Result = result;
        ViewBag.Numerator = numerator;
        ViewBag.Denominator = denominator;
        
        return View("Index");
    }
}