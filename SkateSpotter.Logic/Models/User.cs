namespace SkateSpotter.Logic.Models
{
    public class User
    {
        // Private fields
        private int _userId;
        private string _username;
        private string _passwordHashed;
        private string? _name;

        // Properties
        public int UserId => _userId;
        public string Username => _username;
        public string PasswordHashed => _passwordHashed;
        public string? Name => _name;

        // Constructor
        public User(int userId, string username, string passwordHashed, string? name)
        {
            _userId = userId;
            _username = username;
            _passwordHashed = passwordHashed;
            _name = name;
        }
    }
}