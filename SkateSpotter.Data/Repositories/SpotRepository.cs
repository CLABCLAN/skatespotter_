using Dapper;
using MySql.Data.MySqlClient;
using SkateSpotter.Logic.DTOs;
using SkateSpotter.Logic.DTOs.Spot;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Mappers;
using SkateSpotter.Logic.Models;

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

        public Spot? GetById(int id)
        {
            using var conn = CreateConnection();
            const string sql = @"
        SELECT s.*, u.Username as CreatedByUsername,
               COALESCE(AVG(r.Rating), 0) as GemRating
        FROM spot s
        LEFT JOIN user u ON s.CreatedUserId = u.UserId
        LEFT JOIN review r ON s.SpotId = r.SpotId
        WHERE s.SpotId = @Id
        GROUP BY s.SpotId, u.Username";

            var dto = conn.QueryFirstOrDefault<SpotReadDto>(sql, new { Id = id });
            return dto == null ? null : SpotMapper.ToModel(dto);
        }

        public void Create(Spot spot)
        {
            using var conn = CreateConnection();
            const string sql = @"
        INSERT INTO spot (Name, Latitude, Longitude, CreatedUserId)
        VALUES (@Name, @Latitude, @Longitude, @CreatedUserId)";

            conn.Execute(sql, SpotMapper.ToCreateDto(spot));
        }
    }
}