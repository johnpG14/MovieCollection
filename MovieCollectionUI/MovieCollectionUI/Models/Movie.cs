namespace MovieCollectionUI.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public decimal Rating { get; set; }
        public decimal FanRating { get; set; }
        public string Studio { get; set; }
        public string? FranchiseName { get; set; }
    }
}
