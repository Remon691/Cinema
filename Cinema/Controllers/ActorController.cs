using Cinema.DataAccess;
using Cinema.Models;
using Cinema.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Cinema.Controllers
{
    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActorService _actorService;
        public ActorController() { 
            _context=new ApplicationDbContext();
            _actorService = new ActorService();
        }
        public IActionResult Index(string?query=null)
        {
            var actors= _context.Actors.AsQueryable();
            if (query is not null)
            {
                actors = actors.Where(e => e.Name.ToLower().Contains(query.ToLower().Trim()));
            }
            return View(actors);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Actor Actors,IFormFile img)
        {
            if (img is not null && img.Length > 0) {
                var filename = _actorService.SaveImg(img);
                Actors.Img = filename;

            }
            if (Actors is not null)
            {
                _context.Actors.Add(Actors);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            var value = _context.Actors.SingleOrDefault(c => c.Id == id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult Update(Actor actor, IFormFile img)
        {
            var existingActor = _context.Actors.FirstOrDefault(a => a.Id == actor.Id);

            if (existingActor == null)
                return NotFound();

            // Update normal fields
            existingActor.Name = actor.Name;
            existingActor.Bio = actor.Bio;
            existingActor.Country = actor.Country;
            existingActor.BirthDate = actor.BirthDate;
            existingActor.Rating = actor.Rating;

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
            var del=_context.Actors.SingleOrDefault(a => a.Id == id);
            if (del != null) { 
                _context.Actors.Remove(del);
                _context.SaveChanges();
            }
            if (id <= 0)
                return NotFound();
            return RedirectToAction(nameof(Index));
        }
        
    }
}
