using SkateSpotter.Logic.DTOs.User;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class UserMapper
    {
        public static User ToModel(UserReadDto dto) => new User
        {
            UserId = dto.UserId,
            Username = dto.Username,
            Name = dto.Name
        };

        public static UserCreateDto ToCreateDto(User model) => new UserCreateDto
        {
            Username = model.Username,
            PasswordHashed = model.PasswordHashed,
            Name = model.Name
        };

        public static User ToLoginModel(UserLoginDto dto) => new User
        {
            UserId = dto.UserId,
            Username = dto.Username,
            PasswordHashed = dto.PasswordHashed
        };
    }
}