using Moq;
using SkateSpotter.Logic.Interfaces;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Services;

namespace SkateSpotter.Tests
{
    /// <summary>
    /// Unit tests voor SpotService.
    /// Getest volgens testcases TC-001.1 t/m TC-001.6.
    /// TC-001.7 (niet ingelogd) is een integratietest en valt buiten de scope van unit tests.
    ///
    /// Gebruikte technieken:
    /// - Moq voor het mocken van ISpotRepository
    /// - xUnit [Fact] voor enkelvoudige tests
    /// - xUnit [Theory] + [InlineData] voor tests met meerdere invoerwaarden
    /// - Arrange-Act-Assert patroon
    /// </summary>
    public class SpotServiceTests
    {
        private readonly Mock<ISpotRepository> _mockRepository;
        private readonly SpotService _spotService;

        public SpotServiceTests()
        {
            _mockRepository = new Mock<ISpotRepository>();
            _spotService = new SpotService(_mockRepository.Object);
        }

        /// <summary>
        /// TC-001.1 — Controleert of een geldige spot correct wordt opgeslagen.
        /// Verwachting: repository wordt exact één keer aangeroepen.
        /// </summary>
        [Fact]
        public void Create_GeldigeSpot_WordtOpgeslagen()
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, "Vondelpark", 52.3580m, 4.8686m, user);

            // Act
            _spotService.Create(spot);

            // Assert
            _mockRepository.Verify(r => r.Create(spot), Times.Once);
        }

        /// <summary>
        /// TC-001.2 — Controleert of een lege naam een ArgumentException geeft.
        /// Verwachting: exception met melding "Naam is verplicht.", repository nooit aangeroepen.
        /// </summary>
        [Fact]
        public void Create_NaamOntbreekt_GooitArgumentException()
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, "", 52.3580m, 4.8686m, user);

            // Act
            var exception = Assert.Throws<ArgumentException>(() => _spotService.Create(spot));

            // Assert
            Assert.Equal("Naam is verplicht.", exception.Message);
            _mockRepository.Verify(r => r.Create(It.IsAny<Spot>()), Times.Never);
        }

        /// <summary>
        /// TC-001.3 — Controleert of een naam met speciale tekens of meer dan 20 tekens
        /// een ArgumentException geeft.
        /// Verwachting: exception met melding over ongeldige naam, repository nooit aangeroepen.
        /// </summary>
        [Theory]
        [InlineData("Spot@Centrum!")]            // speciale tekens
        [InlineData("DezeNaamIsVeelEnVeelTeLang")] // meer dan 20 tekens
        [InlineData("Spot#1")]                   // hekje niet toegestaan
        public void Create_OngeldigenNaam_GooitArgumentException(string naam)
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, naam, 52.3580m, 4.8686m, user);

            // Act
            var exception = Assert.Throws<ArgumentException>(() => _spotService.Create(spot));

            // Assert
            Assert.Equal("Ongeldige naam: geen speciale tekens en maximaal 20 tekens.", exception.Message);
            _mockRepository.Verify(r => r.Create(It.IsAny<Spot>()), Times.Never);
        }

        /// <summary>
        /// TC-001.4 — Controleert of een ontbrekende locatie (0,0) een ArgumentException geeft.
        /// Verwachting: exception met melding "Locatie ontbreekt.", repository nooit aangeroepen.
        /// </summary>
        [Fact]
        public void Create_LocatieOntbreekt_GooitArgumentException()
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, "Vondelpark", 0, 0, user);

            // Act
            var exception = Assert.Throws<ArgumentException>(() => _spotService.Create(spot));

            // Assert
            Assert.Equal("Locatie ontbreekt.", exception.Message);
            _mockRepository.Verify(r => r.Create(It.IsAny<Spot>()), Times.Never);
        }

        /// <summary>
        /// TC-001.5 — Controleert of een locatie buiten het geldige bereik een ArgumentException geeft.
        /// Latitude: -90 tot 90 | Longitude: -180 tot 180
        /// Verwachting: exception met melding "Ongeldige locatie.", repository nooit aangeroepen.
        /// </summary>
        [Theory]
        [InlineData(91, 0)]    // latitude te hoog
        [InlineData(-91, 0)]   // latitude te laag
        [InlineData(0, 181)]   // longitude te hoog
        [InlineData(0, -181)]  // longitude te laag
        public void Create_OngeldigeLocatie_GooitArgumentException(decimal lat, decimal lng)
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, "Vondelpark", lat, lng, user);

            // Act
            var exception = Assert.Throws<ArgumentException>(() => _spotService.Create(spot));

            // Assert
            Assert.Equal("Ongeldige locatie.", exception.Message);
            _mockRepository.Verify(r => r.Create(It.IsAny<Spot>()), Times.Never);
        }

        /// <summary>
        /// TC-001.6 — Controleert of een database fout correct wordt doorgegeven.
        /// Verwachting: exception van de repository komt door naar de aanroeper.
        /// </summary>
        [Fact]
        public void Create_DatabaseFout_GooitException()
        {
            // Arrange
            var user = new User(1, "testuser", string.Empty, null);
            var spot = new Spot(0, "Vondelpark", 52.3580m, 4.8686m, user);

            _mockRepository
                .Setup(r => r.Create(It.IsAny<Spot>()))
                .Throws(new Exception("Database onbereikbaar"));

            // Act
            var exception = Assert.Throws<Exception>(() => _spotService.Create(spot));

            // Assert
            Assert.Equal("Database onbereikbaar", exception.Message);
        }
    }
}