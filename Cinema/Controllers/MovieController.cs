using Cinema.DataAccess;
using Cinema.Models;
using Cinema.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActorService _actorService;

        public MovieController()
        {
            _context = new ApplicationDbContext();
            _actorService = new ActorService();

        }
        public IActionResult Index()
        {
            var Movies = _context.Movies.Include(e=>e.Category).Include(e=>e.Cinema).ToList();
            return View(Movies);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            ViewBag.Cinemas = new SelectList(_context.Cinemaas, "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Movie Movies, IFormFile img, List<IFormFile> subImgs)
        {
            // تجاهل validation الـ MainImg لأننا بنحفظه يدوياً
            

            

            // Main Image
            var filename = Guid.NewGuid() + Path.GetExtension(img.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);
            using (var stream = System.IO.File.Create(path))
            {
                img.CopyTo(stream);
            }
            Movies.MainImg = filename;

            // Sub Images
            Movies.SubImages = new List<string>();
            if (subImgs != null && subImgs.Count > 0)
            {
                foreach (var subImg in subImgs)
                {
                    var subFilename = Guid.NewGuid() + Path.GetExtension(subImg.FileName);
                    var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", subFilename);
                    using (var stream = System.IO.File.Create(subPath))
                    {
                        subImg.CopyTo(stream);
                    }
                    Movies.SubImages.Add(subFilename);
                }
            }

            _context.Movies.Add(Movies);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            var value = _context.Movies.SingleOrDefault(c => c.Id == id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult Update(Movie movies, IFormFile img, List<IFormFile> subImgs)
        {
            var existingActor = _context.Movies.FirstOrDefault(a => a.Id == movies.Id);

            if (existingActor == null)
                return NotFound();

            // Update normal fields
            existingActor.Name = movies.Name;
            existingActor.Price = movies.Price;
            existingActor.Des = movies.Des;
            existingActor.Status = movies.Status;
            existingActor.DateTime = movies.DateTime;
            existingActor.CategoryId = movies.CategoryId;
            existingActor.CinemaId = movies.CinemaId;
            // Image handling
            if (img != null && img.Length > 0)
            {
                var newImg = _actorService.SaveImg(img);
                existingActor.MainImg = newImg;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var del = _context.Movies.SingleOrDefault(a => a.Id == id);
            if (del != null)
            {
                _context.Movies.Remove(del);
                _context.SaveChanges();
            }
            if (id <= 0)
                return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
