using SkateSpotter.Logic.DTOs.Review;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class ReviewMapper
    {
        public static Review ToModel(ReviewReadDto dto) => new Review
        {
            ReviewId = dto.ReviewId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            UserId = dto.UserId,
            Username = dto.Username,
            SpotId = dto.SpotId
        };

        public static ReviewCreateDto ToCreateDto(Review model) => new ReviewCreateDto
        {
            Rating = model.Rating,
            Comment = model.Comment,
            UserId = model.UserId,
            SpotId = model.SpotId
        };
    }
}