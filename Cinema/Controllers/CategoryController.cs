using Cinema.DataAccess;
using Cinema.Models;
using Cinema.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActorService _actorService;
        public CategoryController()
        {
            _context = new ApplicationDbContext();
            _actorService = new ActorService();
        }
        public IActionResult Index(string? query = null)
        {
            var Category = _context.Categories.AsQueryable();
            if (query is not null)
            {
                Category = Category.Where(e => e.Name.ToLower().Contains(query.ToLower().Trim()));
            }
            return View(Category);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category Category)
        {
            
            
                _context.Categories.Add(Category);
                _context.SaveChanges();
           

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            var value = _context.Categories.SingleOrDefault(c => c.Id == id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult Update(Category Category)
        {
            var existingActor = _context.Categories.FirstOrDefault(a => a.Id == Category.Id);

            if (existingActor == null)
                return NotFound();

            // Update normal fields
            existingActor.Name = Category.Name;
            

            // Image handling
            

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var del = _context.Categories.SingleOrDefault(a => a.Id == id);
            if (del != null)
            {
                _context.Categories.Remove(del);
                _context.SaveChanges();
            }
            if (id <= 0)
                return NotFound();
            return RedirectToAction(nameof(Index));
        }

    }
}

