namespace SkateSpotter.Logic.DTOs.User
{
    public class UserReadDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Name { get; set; }
    }
}