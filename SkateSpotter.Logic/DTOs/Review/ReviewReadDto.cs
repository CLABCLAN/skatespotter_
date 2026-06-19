namespace SkateSpotter.Logic.DTOs.Review
{
    public class ReviewReadDto
    {
        public int ReviewId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int SpotId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Latitude { get; set; } 
        public decimal Longitude { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}