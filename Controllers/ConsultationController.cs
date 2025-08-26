using Microsoft.AspNetCore.Mvc;
using Wits_ehub.Data;
using Wits_ehub.Models;

public class ConsultationController : Controller
{
    private readonly AppDbContext _context;

    public ConsultationController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Consultation model)
    {
        System.Diagnostics.Debug.WriteLine("🔍 ModelState.IsValid: " + ModelState.IsValid);
        System.Diagnostics.Debug.WriteLine("🔍 UserId from session: " + HttpContext.Session.GetString("UserId"));

        var userId = Convert.ToInt32(HttpContext.Session.GetString("UserId"));
        model.UserId = userId;


        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Validation Error: " + error.ErrorMessage);
            }
            return View(model);
        }

        _context.Consultations.Add(model);
        _context.SaveChanges();
        TempData["ConfirmationDate"] = model.Date.ToString("dd MMM yyyy"); // e.g., 06 Aug 2025
        TempData["ConfirmationTime"] = model.TimeSlot;
        TempData["SuccessMessage"] = "Consultation booked successfully!";
        System.Diagnostics.Debug.WriteLine("✅ Redirecting to Dashboard");
        return RedirectToAction("Dashboard", "User");
    }

}

