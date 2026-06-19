using Dapper;
using MySql.Data.MySqlClient;
using SkateSpotter.Logic.DTOs;
using SkateSpotter.Logic.DTOs.Spot;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Mappers;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Exceptions;

namespace SkateSpotter.Data.Repositories
{
    public class SpotRepository : ISpotRepository
    {
        private readonly string _connectionString;

        public SpotRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private MySqlConnection CreateConnection() => new MySqlConnection(_connectionString);

        public IEnumerable<Spot> GetAll()
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
        SELECT s.*, u.Username as CreatedByUsername,
               COALESCE(AVG(r.Rating), 0) as GemRating,
               COUNT(r.ReviewId) as ReviewCount
        FROM spot s
        LEFT JOIN user u ON s.CreatedUserId = u.UserId
        LEFT JOIN review r ON s.SpotId = r.SpotId
        GROUP BY s.SpotId, u.Username";

                return conn.Query<SpotReadDto>(sql).Select(SpotMapper.ToModel);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van spots.", ex);
            }
        }

        public Spot? GetById(int id)
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
        SELECT s.*, u.Username as CreatedByUsername,
               COALESCE(AVG(r.Rating), 0) as GemRating,
               COUNT(r.ReviewId) as ReviewCount
        FROM spot s
        LEFT JOIN user u ON s.CreatedUserId = u.UserId
        LEFT JOIN review r ON s.SpotId = r.SpotId
        WHERE s.SpotId = @Id
        GROUP BY s.SpotId, u.Username";

                var dto = conn.QueryFirstOrDefault<SpotReadDto>(sql, new { Id = id });
                return dto == null ? null : SpotMapper.ToModel(dto);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van de spot.", ex);
            }
        }

        public void Create(Spot spot)
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
        INSERT INTO spot (Name, Latitude, Longitude, CreatedUserId)
        VALUES (@Name, @Latitude, @Longitude, @CreatedUserId)";

                conn.Execute(sql, SpotMapper.ToCreateDto(spot));
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het aanmaken van de spot.", ex);
            }
        }
    }
}