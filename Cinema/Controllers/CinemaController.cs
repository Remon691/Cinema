using Cinema.DataAccess;
using Cinema.Models;
using Cinema.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActorService _actorService;

        public CinemaController()
        {
            _context = new ApplicationDbContext();
            _actorService = new ActorService();

        }
        public IActionResult Index()
        {
            var cinemas = _context.Cinemaas.AsQueryable();

            return View(cinemas);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Cinemaa cinema, IFormFile img)
        {
            var filename = Guid.NewGuid() + Path.GetExtension(img.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);

            using (var stream = System.IO.File.Create(path))
            {
                img.CopyTo(stream);
            }

            cinema.Img = filename;

            _context.Cinemaas.Add(cinema);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            var value = _context.Cinemaas.SingleOrDefault(c => c.Id == id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult Update(Cinemaa cinema, IFormFile img)
        {
            var existingActor = _context.Cinemaas.FirstOrDefault(a => a.Id == cinema.Id);

            if (existingActor == null)
                return NotFound();

            // Update normal fields
            existingActor.Name = cinema.Name;
            existingActor.Description = cinema.Description;
            existingActor.Address = cinema.Address;
            existingActor.ScreensCount = cinema.ScreensCount;
            existingActor.Rating = cinema.Rating;
            existingActor.PhoneNumber = cinema.PhoneNumber;
            existingActor.CreatedAt = cinema.CreatedAt;
            existingActor.IsActive = cinema.IsActive;

            // Image handling
            if (img != null && img.Length > 0)
            {
                var newImg = _actorService.SaveImg(img);
                existingActor.Img = newImg;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var del = _context.Cinemaas.SingleOrDefault(a => a.Id == id);
            if (del != null)
            {
                _context.Cinemaas.Remove(del);
                _context.SaveChanges();
            }
            if (id <= 0)
                return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
