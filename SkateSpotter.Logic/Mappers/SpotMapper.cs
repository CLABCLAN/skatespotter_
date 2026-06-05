using SkateSpotter.Logic.DTOs.Spot;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Mappers
{
    public static class SpotMapper
    {
        public static Spot ToModel(SpotReadDto dto) => new Spot
        {
            SpotId = dto.SpotId,
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            CreatedUserId = dto.CreatedUserId,
            CreatedByUsername = dto.CreatedByUsername,
            GemRating = dto.GemRating,
            ReviewCount = dto.ReviewCount
        };

        public static SpotCreateDto ToCreateDto(Spot model) => new SpotCreateDto
        {
            Name = model.Name,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            CreatedUserId = model.CreatedUserId
        };
    }
}