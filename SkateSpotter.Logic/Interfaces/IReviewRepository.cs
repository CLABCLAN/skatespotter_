using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Interfaces
{
    public interface IReviewRepository
    {
        IEnumerable<Review> GetBySpotId(int spotId);
        void Create(Review review);
    }
}