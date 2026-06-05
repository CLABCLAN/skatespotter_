namespace SkateSpotter.Logic.DTOs.User
{
    public class UserLoginDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHashed { get; set; } = string.Empty;
    }
}