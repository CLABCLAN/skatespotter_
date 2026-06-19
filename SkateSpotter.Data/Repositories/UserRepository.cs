using Dapper;
using MySql.Data.MySqlClient;
using SkateSpotter.Logic.DTOs;
using SkateSpotter.Logic.DTOs.User;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Mappers;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Exceptions;

namespace SkateSpotter.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private MySqlConnection CreateConnection() => new MySqlConnection(_connectionString);

        public User? GetById(int id)
        {
            try
            {
                using var conn = CreateConnection();
                var dto = conn.QueryFirstOrDefault<UserReadDto>(
                    "SELECT UserId, Username, Name FROM user WHERE UserId = @Id", new { Id = id });
                return dto == null ? null : UserMapper.ToModel(dto);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van de gebruiker.", ex);
            }
        }

        public User? GetByUsername(string username)
        {
            try
            {
                using var conn = CreateConnection();
                var dto = conn.QueryFirstOrDefault<UserLoginDto>(
                    "SELECT UserId, Username, PasswordHashed FROM user WHERE Username = @Username",
                    new { Username = username });
                return dto == null ? null : UserMapper.ToLoginModel(dto);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van de gebruiker.", ex);
            }

        }


        public void Create(User user)
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
        INSERT INTO user (Username, PasswordHashed, Name)
        VALUES (@Username, @PasswordHashed, @Name)";
                conn.Execute(sql, UserMapper.ToCreateDto(user));
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het aanmaken van de gebruiker.", ex);
            }
        }
    }
}