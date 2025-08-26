using Microsoft.AspNetCore.Mvc;
using Wits_ehub.Data;
using Wits_ehub.Models;
using Wits_ehub.ViewModels;

namespace Wits_ehub.Controllers
{
    public class EventController : Controller
    {
        private readonly AppDbContext _context;

        public EventController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Dashboard()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login", "User");

            var userId = _context.Users
        .Where(u => u.Email == userEmail)
        .Select(u => u.Id)
        .FirstOrDefault();

            
            var events = _context.Events
            .Where(e => e.UserId == userId && !e.IsDeleted)
            .GroupBy(e => new { e.Title, e.EventDate, e.StartTime })
            .Select(g => g.First())
            .ToList();



            return View(events); // show the dashboard with event list
        }

        
        [HttpGet]
        public IActionResult Create()
        {

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return RedirectToAction("UnauthorizedAccess", "Home");

            var model = new EventFormViewModel()
            
            {
                EventDate = DateTime.Today,           // ✅ Sets today's date
                     
                MaxCapacity = 1                       // ✅ Sets a sensible default
            };

            // ✅ No need for UserId here
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EventFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (model.EventDate < DateTime.Today)
            {
                ModelState.AddModelError("EventDate", "Event date cannot be in the past.");
                return View(model);
            }

            
            


            var email = HttpContext.Session.GetString("UserEmail");
            var userId = _context.Users
                .Where(u => u.Email == email)
                .Select(u => u.Id)
                .FirstOrDefault();

            var exists = _context.Events.Any(e =>
            e.Title == model.Title &&
            e.EventDate == model.EventDate &&
            e.StartTime == model.StartTime.TimeOfDay &&
            e.UserId == userId &&
            !e.IsDeleted);

            if (exists)
            {
                ModelState.AddModelError("", "An event with this title, date, and time already exists.");
                return View(model);
            }

            var newEvent = new Event
            {
                Title = model.Title,
                Description = model.Description,
                EventDate = model.EventDate,
                StartTime = model.StartTime.TimeOfDay,
                Venue = model.Venue,
                MaxCapacity = model.MaxCapacity,
                UserId = userId // ✅ Set manually here
            };

            _context.Events.Add(newEvent);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Event created successfully!";
            return RedirectToAction("Dashboard", "Event");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            var studentEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(studentEmail))
                return RedirectToAction("Login", "User");

            var userId = _context.Users
        .Where(u => u.Email == studentEmail)
        .Select(u => u.Id)
        .FirstOrDefault();

            var isRegistered = _context.EventRegistrations
       .Any(r => r.EventId == id && r.UserId == userId);

            ViewBag.IsRegistered = isRegistered;

            // Only show success message if redirected from Register
            if (TempData["FromRegister"] == null)
            {
                TempData.Remove("SuccessMessage");
                TempData.Remove("ErrorMessage");
            }

            return View(ev);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(int eventId)
        {
            var studentEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(studentEmail))
                return RedirectToAction("Login", "User");


            var userId = _context.Users
            .Where(u => u.Email == studentEmail)
            .Select(u => u.Id)
            .FirstOrDefault();

            var alreadyRegistered = _context.EventRegistrations
                .Any(r => r.EventId == eventId && r.UserId == userId);

            if (alreadyRegistered)
            {
                TempData["ErrorMessage"] = "You are already registered for this event.";
                TempData["FromRegister"] = true;
                return RedirectToAction("Details", new { id = eventId });
            }

            var registration = new EventRegistration
            {
                EventId = eventId,
                UserId = userId,
                RegisteredAt = DateTime.Now

            };

            _context.EventRegistrations.Add(registration);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Successfully registered!";
            TempData["FromRegister"] = true;
            return RedirectToAction("Details", new { id = eventId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
                return NotFound();

            var userEmail = HttpContext.Session.GetString("UserEmail");
            var userId = _context.Users
                .Where(u => u.Email == userEmail)
                .Select(u => u.Id)
                .FirstOrDefault();

            if (ev.UserId != userId)
                return Unauthorized(); // Prevent users from deleting others' events

            ev.IsDeleted = true;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Event deleted successfully.";
            return RedirectToAction("Dashboard");
        }
    }
}