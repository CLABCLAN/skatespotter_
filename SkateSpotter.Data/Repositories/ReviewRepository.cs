using Dapper;
using MySql.Data.MySqlClient;
using SkateSpotter.Logic.DTOs.Review;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Mappers;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Exceptions;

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
            try
            {
                using var conn = CreateConnection();
                return conn.Query<ReviewReadDto>("SELECT * FROM review").Select(ReviewMapper.ToModel);

            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van reviews.", ex);
            }
        }

        public IEnumerable<Review> GetBySpotId(int spotId)
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
            SELECT r.ReviewId, r.Rating, r.Comment, r.SpotId,
                   u.UserId, u.Username
            FROM review r
            LEFT JOIN user u ON r.UserId = u.UserId
            WHERE r.SpotId = @SpotId";

                return conn.Query<ReviewReadDto>(sql, new { SpotId = spotId })
                           .Select(ReviewMapper.ToModel);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het ophalen van reviews voor de opgegeven spot.", ex);
            }
        }

        public void Create(Review review)
        {
            try
            {
                using var conn = CreateConnection();
                const string sql = @"
            INSERT INTO review (Rating, Comment, UserId, SpotId)
            VALUES (@Rating, @Comment, @UserId, @SpotId)";


                conn.Execute(sql, ReviewMapper.ToCreateDto(review));
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Fout bij het aanmaken van de review.", ex);
            }
        } 
    }
}