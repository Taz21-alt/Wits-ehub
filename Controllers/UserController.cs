using Microsoft.AspNetCore.Mvc;
using Wits_ehub.Models;
using Wits_ehub.Data;
namespace Wits_ehub.Controllers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Wits_ehub.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;



public class UserController : Controller
    {

            private readonly AppDbContext _context;
            private readonly IPasswordHasher<User> _hasher;
    public UserController(AppDbContext context, IPasswordHasher<User> hasher)
    {
        _context = context;
        _hasher = new PasswordHasher<User>();


    }



    // Show the empty form



    [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


    [HttpPost]
    public IActionResult Register(User model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Normalize role input
        var role = model.Role?.Trim().ToLower();

        // Check for existing email
        var emailExists = _context.Users.Any(u => u.Email == model.Email);

        // Check for existing student number only if it's provided and role is not employee
        var studentNumberExists = !string.IsNullOrEmpty(model.StudentNumber) &&
                                  role != "employee" &&
                                  _context.Users.Any(u => u.StudentNumber == model.StudentNumber);

        if (emailExists || studentNumberExists)
        {
            if (emailExists)
                ModelState.AddModelError("Email", "This email is already registered.");

            if (studentNumberExists)
                ModelState.AddModelError("StudentNumber", "This student number is already registered.");

            return View(model);
        }
        var hasher = new PasswordHasher<User>();
        var hashedPassword = hasher.HashPassword(model, model.Password);

        // Create new user
        var newUser = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Password = hashedPassword,
            Role = model.Role,
            StudentNumber = role == "student" ? model.StudentNumber : null,
            CellNumber = model.CellNumber ?? "",
            BusinessName = role == "employee" ? null : model.BusinessName ?? "",
            BusinessSector = role == "employee" ? null : model.BusinessSector ?? "",
            IsBusinessRegistered = model.IsBusinessRegistered,
            ConfirmPassword = model.ConfirmPassword,
        };

        Console.WriteLine("Registering user: " + model.Email + " | Role: " + model.Role);

        _context.Users.Add(newUser);
        _context.SaveChanges();
        Console.WriteLine("User saved to DB: " + newUser.Email);

        TempData["SuccessMessage"] = "Registration successful! Please log in.";
        return RedirectToAction("Welcome", "User");
    }


    [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            ViewBag.Error = "Invalid login. Please try again.";
            return View();
        }

        bool isValid = false;

        if (!string.IsNullOrEmpty(user.Password) && user.Password.Length < 30)
        {
            // Legacy plain-text password
            isValid = password == user.Password;

            if (isValid)
            {
                // Upgrade to hashed password
                user.Password = _hasher.HashPassword(user, password);
                _context.SaveChanges();
                System.Diagnostics.Debug.WriteLine($"🔐 Password upgraded for: {user.Email}");
            }
        }
        else
        {
            var result = _hasher.VerifyHashedPassword(user, user.Password, password);
            isValid = result == PasswordVerificationResult.Success;
        }

        if (!isValid)
        {
            ViewBag.Error = "Invalid login. Please try again.";
            return View();
        }

        // Create claims
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim("FirstName", user.FirstName)
    };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        // Sign in
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
            });

        // Optional: still store in session if needed
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("FirstName", user.FirstName);
        HttpContext.Session.SetString("UserRole", user.Role);
        HttpContext.Session.SetString("UserId", user.Id.ToString());

        // Redirect based on role
        if (user.Role == "Employee")
            return RedirectToAction("Dashboard", "Event");
        else if (user.Role == "Admin")
            return RedirectToAction("ViewUsers", "User");
        else
            return RedirectToAction("Dashboard", "User");
    }

    public IActionResult Welcome()
            {
                return View();
            }
        
        
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            System.Diagnostics.Debug.WriteLine("🧭 Dashboard loaded for: " + email);

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            // Set ViewBag values only if user is found
            if (user == null)
                return RedirectToAction("Login");

            ViewBag.FirstName = user.FirstName;
            ViewBag.LastName = user.LastName;
            ViewBag.Email = user.Email;
            ViewBag.StudentNumber = user.StudentNumber;
            ViewBag.CellNumber = user.CellNumber;
            

            var events = _context.Events.ToList();
            ViewBag.Events = events;


            return View(user);
        }
        [HttpGet]
        public IActionResult Edit()
        {
            string email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return RedirectToAction("Login");

            var viewModel = new UserEditViewModel
            {
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CellNumber = user.CellNumber,
                StudentNumber = user.StudentNumber,
                BusinessName = user.BusinessName,
                IsBusinessRegistered = user.IsBusinessRegistered,
                BusinessSector = user.BusinessSector

            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(UserEditViewModel updated)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Validation Error: " + error.ErrorMessage);
                }
                return View(updated);
            }

            var existing = _context.Users.FirstOrDefault(u => u.Email == updated.Email);

            if (existing != null)
            {
                existing.FirstName = updated.FirstName;
                existing.LastName = updated.LastName;
                existing.CellNumber = updated.CellNumber;
                existing.StudentNumber = updated.StudentNumber;
                existing.BusinessName = updated.BusinessName;
                existing.IsBusinessRegistered = updated.IsBusinessRegistered;
                existing.BusinessSector = updated.BusinessSector;


                _context.SaveChanges();
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }

            return RedirectToAction("Dashboard", "User");
        }
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }
    [HttpPost]
    public IActionResult ForgotPassword(string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            ViewBag.Message = "No account found with that email.";
            return View();
        }

        // ✅ Generate a secure token
        var token = Guid.NewGuid().ToString();

        // ✅ Save token and expiry
        user.PasswordResetToken = token;
        user.TokenExpiry = DateTime.Now.AddHours(1);
        _context.SaveChanges();

        // ✅ Build reset link
        var resetLink = Url.Action("ResetPassword", "User", new { token = token }, Request.Scheme);

        return Redirect(resetLink);
    }
    [HttpGet]
    public IActionResult ResetPassword(string token)
    {
        var user = _context.Users.FirstOrDefault(u => u.PasswordResetToken == token && u.TokenExpiry > DateTime.Now);

        if (user == null)
        {
            ViewBag.Message = "Invalid or expired token.";
            return View("ForgotPassword");
        }

        return View(new ResetPasswordViewModel { Token = token });
    }
    [HttpPost]
    public IActionResult ResetPassword(ResetPasswordViewModel model)
    {
        if (model.NewPassword != model.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords do not match.");
            return View(model);
        }

        var user = _context.Users.FirstOrDefault(u => u.PasswordResetToken == model.Token && u.TokenExpiry > DateTime.Now);

        if (user == null)
        {
            ViewBag.Message = "Invalid or expired token.";
            return View("ForgotPassword");
        }
        var hasher = new PasswordHasher<User>();
        user.Password = hasher.HashPassword(user, model.NewPassword);
        user.PasswordResetToken = null;
        user.TokenExpiry = null;
        _context.SaveChanges();

        ViewBag.Message = "Password successfully reset.";
        return View("Login"); // Or redirect to login
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(); // Ends the user's authentication session
        HttpContext.Session.Clear();      // Optional: clears session data
        TempData.Remove("SuccessMessage");
        return RedirectToAction("Welcome", "User"); // Redirect to your welcome page
    }

}







