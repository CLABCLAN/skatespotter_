namespace SkateSpotter.Logic.Models
{
    public class Review
    {
        // Private fields
        private int _reviewId;
        private int _rating;
        private string? _comment;
        private int _spotId;
        private User _user;

        // Properties
        public int ReviewId => _reviewId;
        public int Rating => _rating;
        public string? Comment => _comment;
        public int SpotId => _spotId;
        public User User => _user;

        // Constructor
        public Review(int reviewId, int rating, string? comment, int spotId, User user)
        {
            _reviewId = reviewId;
            _rating = rating;
            _comment = comment;
            _spotId = spotId;
            _user = user;
        }
    }
}