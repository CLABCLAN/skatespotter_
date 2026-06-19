namespace SkateSpotter.Logic.DTOs.Review
{
    public class ReviewCreateDto
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int UserId { get; set; }
        public int SpotId { get; set; }
    }
}