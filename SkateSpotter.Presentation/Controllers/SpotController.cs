using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkateSpotter.Logic.Services;
using SkateSpotter.Logic.Models;
using SkateSpotter.Presentation.Models;
using System.Security.Claims;

namespace SkateSpotter.Presentation.Controllers
{
    public class SpotController : Controller
    {
        private readonly SpotService _spotService;
        private readonly ReviewService _reviewService;

        public SpotController(SpotService spotService, ReviewService reviewService)
        {
            _spotService = spotService;
            _reviewService = reviewService;
        }

        public IActionResult Index()
        {
            var spots = _spotService.GetAll();
            return View(spots);
        }

        public IActionResult Detail(int id)
        {
            var spot = _spotService.GetById(id);
            if (spot == null) return NotFound();

            var reviews = _reviewService.GetBySpotId(id).ToList();

            // tijdelijk — verwijder dit na het debuggen
            Console.WriteLine($"Aantal reviews gevonden: {reviews.Count}");
            foreach (var r in reviews)
            {
                Console.WriteLine($"Review: {r.ReviewId} | Rating: {r.Rating} | Username: {r.Username} | SpotId: {r.SpotId}");
            }

            spot.Reviews = reviews;
            return View(spot);
        }

        [Authorize]
        public IActionResult Create(decimal? lat, decimal? lng)
        {
            var vm = new SpotCreateViewModel
            {
                Latitude = lat ?? 0,
                Longitude = lng ?? 0
            };
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SpotCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var spot = new Spot
            {
                Name = vm.Name,
                Latitude = vm.Latitude,
                Longitude = vm.Longitude,
                CreatedUserId = userId
            };

            try
            {
                _spotService.Create(spot);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }
    }
}