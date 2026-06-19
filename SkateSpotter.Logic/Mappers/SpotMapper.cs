using SkateSpotter.Logic.DTOs.Spot;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class SpotMapper
    {
        public static Spot ToModel(SpotReadDto dto) => new Spot(
            dto.SpotId,
            dto.Name,
            dto.Latitude,
            dto.Longitude,
            new User(dto.CreatedUserId, dto.CreatedByUsername, string.Empty, null),
            dto.GemRating,
            dto.ReviewCount
        );

        public static SpotCreateDto ToCreateDto(Spot model) => new SpotCreateDto
        {
            Name = model.Name,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            CreatedUserId = model.CreatedBy.UserId
        };
    }
}