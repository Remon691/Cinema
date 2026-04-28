using Cinema.DataAccess;
using Cinema.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController( )
        {
            _context = new ApplicationDbContext();
        }
        public IActionResult Index()
        {
            var model = new ActorWithCategoryWithMovieWithCinemaVM
            {
                Actors= _context.Actors.ToList(),
                Movies = _context.Movies.ToList(),
                MoviesCount = _context.Movies.Count(),
                ActorsCount = _context.Actors.Count(),
                CategoriesCount = _context.Categories.Count(),
                CinemasCount = _context.Cinemaas.Count()
            };

            return View(model);
        }
    }
}
