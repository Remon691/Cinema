namespace Cinema.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string Bio { get; set; }    
        public DateTime BirthDate { get; set; }
        public string Country { get; set; }    
        public double Rating { get; set; }     
        public ICollection<MovieActor> MovieActors { get; set; }

    }
}
