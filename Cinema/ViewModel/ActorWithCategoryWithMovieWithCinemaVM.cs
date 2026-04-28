using Cinema.Models;

namespace Cinema.ViewModel
{
    public class ActorWithCategoryWithMovieWithCinemaVM
    {

        public List<Movie> Movies { get; set; }
        public List<Actor> Actors { get; set; }
        public int MoviesCount { get; set; }
        public int ActorsCount { get; set; }
        public int CategoriesCount { get; set; }
        public int CinemasCount { get; set; }

    }
}
