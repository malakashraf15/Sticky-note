using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sticky_note.Models;

namespace sticky_note.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StickyNoteContext _context;

        public HomeController(ILogger<HomeController> logger, StickyNoteContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index()
        {
          if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Auth", "User");
            }
            int userId = HttpContext.Session.GetInt32("UserId").Value;
            var userNotes = _context.StickyNotes
                                    .Where(n => n.UserId == userId)
                                    .OrderByDescending(n => n.CreatedAt)
                                    .ToList();
            var model = new StickyNoteViewModel
            {
                Notes = userNotes,
                NewNote = new StickyNote()

            };
            return View(model);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            var note = _context.StickyNotes.FirstOrDefault(n => n.Id == id && n.UserId == userId.Value);

            if (note == null)
            {
                return NotFound();
            }
            return Json(note); 
        }


        [HttpPost]
        public IActionResult Save(StickyNoteViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Auth", "User");
            }

            if (model.IsEdit)
            {
                var note = _context.StickyNotes.FirstOrDefault(n => n.Id == model.NewNote.Id && n.UserId == userId.Value);
                if (note == null) return NotFound();

                note.Title = model.NewNote.Title;
                note.Description = model.NewNote.Description;
                note.Color = model.NewNote.Color;
                note.Shape = model.NewNote.Shape;
                note.FontType = model.NewNote.FontType;
                _context.StickyNotes.Update(note);
            }
            else
            {
                model.NewNote.UserId = userId.Value;
                model.NewNote.CreatedAt = DateTime.Now;
                _context.StickyNotes.Add(model.NewNote);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Auth", "User");
            }
            var note = _context.StickyNotes.FirstOrDefault(n => n.Id == id && n.UserId == userId.Value);
            if (note == null)
            {
                return NotFound();
            }
            _context.StickyNotes.Remove(note);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
