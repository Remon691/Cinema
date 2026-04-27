namespace Cinema.Models
{
    public class Cinemaa
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int ScreensCount { get; set; }
        public double Rating { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Movie> Movies { get; set; }
    }
}
