using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Models;

namespace SkateSpotter.Logic.Services
{
    public class ReviewService
    {
        private readonly ISpotRepository _spotRepository;
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(ISpotRepository spotRepository, IReviewRepository reviewRepository)
        {
            _spotRepository = spotRepository;
            _reviewRepository = reviewRepository;
        }

        public IEnumerable<Review> GetBySpotId(int spotId) =>
            _reviewRepository.GetBySpotId(spotId);

        public void Create(Review review)
        {
            if (review.Rating < 1 || review.Rating > 5)
                throw new ArgumentException("Rating moet tussen 1 en 5 zijn.");

            // Was: review.UserId → nu via object
            if (review.User == null || review.User.UserId <= 0)
                throw new ArgumentException("Ongeldige gebruiker.");

            if (review.SpotId == null || review.SpotId <= 0)
                throw new ArgumentException("Ongeldige spot.");

            _reviewRepository.Create(review);
        }
    }
}