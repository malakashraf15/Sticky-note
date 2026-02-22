using Microsoft.AspNetCore.Mvc;
using sticky_note.Models;
using System.Security.Cryptography;
using System.Text;

public class UserController : Controller
{
    private readonly StickyNoteContext _context;

    public UserController(StickyNoteContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Register(User user)
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
        {
            return RedirectToAction("Index", "Home");
        }
        if (_context.Users.Any(u => u.Email == user.Email))
        {
            TempData["Error"] = "Email already in use.";
            return RedirectToAction("Auth");
        }

        user.PasswordHash = HashPassword(user.PasswordHash);
        _context.Users.Add(user);
        _context.SaveChanges();
        return RedirectToAction("Auth");
    }

    [HttpPost]
    public IActionResult Login(User user)
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
        {
            return RedirectToAction("Index", "Home");
        }

        var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);

        if (existingUser == null || !VerifyPassword(user.PasswordHash, existingUser.PasswordHash))
        {
            TempData["Error"] = "Invalid Credentials.";
            return RedirectToAction("Auth");
        }

        HttpContext.Session.SetInt32("UserId", existingUser.UserId);
        HttpContext.Session.SetString("Username", existingUser.Username);
        HttpContext.Session.SetString("Email", existingUser.Email);


        return RedirectToAction("Index", "Home");
    }
    [HttpGet]
    public IActionResult EditProfile()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Auth");

        var user = _context.Users.Find(userId);
        if (user == null) return RedirectToAction("Auth");

        return View(user);
    }

    [HttpPost]
    public IActionResult EditProfile(User model, string CurrentPassword, string NewPassword, string ConfirmNewPassword)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Auth");

        var user = _context.Users.Find(userId);
        if (user == null) return RedirectToAction("Auth");

        if (!string.IsNullOrEmpty(CurrentPassword))
        {
            if (!VerifyPassword(CurrentPassword, user.PasswordHash))
            {
                TempData["Error"] = "Incorrect current password.";
                return View(model);
            }

            if (!string.IsNullOrEmpty(NewPassword) && NewPassword == ConfirmNewPassword)
            {
                user.PasswordHash = HashPassword(NewPassword);
            }
        }

        user.Username = model.Username;
        user.Email = model.Email;
        _context.SaveChanges();
        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction("EditProfile");
    }


    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Auth");
    }

    public string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return string.Empty; 
        }

        using (var sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }

    private bool VerifyPassword(string enteredPassword, string storedHash)
    {
        return HashPassword(enteredPassword) == storedHash;
    }
    public IActionResult Auth()
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

}
