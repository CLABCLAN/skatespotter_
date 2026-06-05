namespace SkateSpotter.Logic.DTOs.User
{
    public class UserCreateDto
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHashed { get; set; } = string.Empty;
        public string? Name { get; set; }
    }
}