using SkateSpotter.Logic.DTOs.User;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class UserMapper
    {
        public static User ToModel(UserReadDto dto) => new User(
        dto.UserId,
        dto.Username,
        string.Empty,
        dto.Name
        );

        public static User ToLoginModel(UserLoginDto dto) => new User(
            dto.UserId,
            dto.Username,
            dto.PasswordHashed,
            null
        );

        public static UserCreateDto ToCreateDto(User model) => new UserCreateDto
        {
            Username = model.Username,
            PasswordHashed = model.PasswordHashed,
            Name = model.Name
        };
    }
}