namespace Movie_Project.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Director { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int CinemaId { get; set; }
        public Cinema Cinema { get; set; }
        public int Price { get; set; }
        public TimeOnly Duration { get; set; }
        public bool Status { get; set; }
        public string MainImage { get; set; }
    }
}
