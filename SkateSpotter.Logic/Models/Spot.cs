namespace SkateSpotter.Logic.Models
{
    public class Spot
    {
        // Private fields
        private int _spotId;
        private string _name;
        private decimal _latitude;
        private decimal _longitude;
        private User _createdBy;
        private double _gemRating;
        private int _reviewCount;
        private List<Review> _reviews;

        // Properties
        public int SpotId => _spotId;
        public string Name => _name;
        public decimal Latitude => _latitude;
        public decimal Longitude => _longitude;
        public User CreatedBy => _createdBy;
        public double GemRating => _reviews.Any()
            ? _reviews.Average(r => r.Rating)
            : _gemRating;
        public int ReviewCount => _reviews.Any() ? _reviews.Count : _reviewCount;
        public IReadOnlyList<Review> Reviews => _reviews.AsReadOnly();

        // Constructor
        public Spot(int spotId, string name, decimal latitude, decimal longitude,
                    User createdBy, double gemRating = 0, int reviewCount = 0)
        {
            _spotId = spotId;
            _name = name;
            _latitude = latitude;
            _longitude = longitude;
            _createdBy = createdBy;
            _gemRating = gemRating;
            _reviewCount = reviewCount;
            _reviews = new List<Review>();
        }

        // Methods
        public void AddReview(Review review)
        {
            _reviews.Add(review);
        }
    }
}