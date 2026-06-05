using Dapper;
using MySql.Data.MySqlClient;
using SkateSpotter.Logic.DTOs.Review;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Mappers;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Data.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly string _connectionString;

        public ReviewRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private MySqlConnection CreateConnection() => new MySqlConnection(_connectionString);

        public IEnumerable<Review> GetAll()
        {
            using var conn = CreateConnection();
            return conn.Query<ReviewReadDto>("SELECT * FROM review").Select(ReviewMapper.ToModel);
        }

        public IEnumerable<Review> GetBySpotId(int spotId)
        {
            using var conn = CreateConnection();
            const string sql = @"
                SELECT r.*, u.Username
                FROM review r
                LEFT JOIN user u ON r.UserId = u.UserId
                WHERE r.SpotId = @SpotId";

            return conn.Query<ReviewReadDto>(sql, new { SpotId = spotId }).Select(ReviewMapper.ToModel);
        }

        public Review? GetById(int id)
        {
            using var conn = CreateConnection();
            var dto = conn.QueryFirstOrDefault<ReviewReadDto>(
                "SELECT * FROM review WHERE ReviewId = @Id", new { Id = id });
            return dto == null ? null : ReviewMapper.ToModel(dto);
        }

        public void Create(Review review)
        {
            using var conn = CreateConnection();
            const string sql = @"
                INSERT INTO review (Rating, Comment, UserId, SpotId)
                VALUES (@Rating, @Comment, @UserId, @SpotId)";

            conn.Execute(sql, ReviewMapper.ToCreateDto(review));
        }
    }
}