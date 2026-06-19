using SkateSpotter.Logic.DTOs.Review;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class ReviewMapper
    {
        public static Review ToModel(ReviewReadDto dto) => new Review(
            dto.ReviewId,
            dto.Rating,
            dto.Comment,
            dto.SpotId,
            new User(dto.UserId, dto.Username, string.Empty, null)
        );

        public static ReviewCreateDto ToCreateDto(Review model) => new ReviewCreateDto
        {
            Rating = model.Rating,
            Comment = model.Comment,
            UserId = model.User.UserId,
            SpotId = model.SpotId
        };
    }
}