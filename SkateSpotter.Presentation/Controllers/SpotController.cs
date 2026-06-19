using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkateSpotter.Logic.Exceptions;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Services;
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
            try
            {
                var spots = _spotService.GetAll();
                return View(spots);
            }
            catch (DatabaseException)
            {
                ViewBag.ErrorMessage = "Probeer later opnieuw.";
                return View(Enumerable.Empty<Spot>());
            }
        }

        public IActionResult Detail(int id)
        {
            try
            {
                var spot = _spotService.GetById(id);
                if (spot == null) return NotFound();

                var reviews = _reviewService.GetBySpotId(id);
                foreach (var review in reviews)
                {
                    spot.AddReview(review);
                }

                return View(spot);
            }
            catch (DatabaseException)
            {
                ViewBag.ErrorMessage = "Probeer later opnieuw.";
                return RedirectToAction(nameof(Index));
            }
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
            var username = User.Identity!.Name ?? "Onbekend";

            var user = new User(userId, username, string.Empty, null);
            var spot = new Spot(0, vm.Name, vm.Latitude, vm.Longitude, user);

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
            catch (DatabaseException)
            {
                ModelState.AddModelError("", "Probeer later opnieuw.");
                return View(vm);
            }
        }
    }
}