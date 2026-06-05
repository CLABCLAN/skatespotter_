namespace SkateSpotter.Logic.DTOs.Spot
{
    public class SpotCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int CreatedUserId { get; set; }
    }
}