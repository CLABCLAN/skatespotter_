using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkateSpotter.Logic.Exceptions;
using SkateSpotter.Logic.Models;
using SkateSpotter.Logic.Services;
using SkateSpotter.Presentation.Models;
using System.Security.Claims;

namespace SkateSpotter.Presentation.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [Authorize]
        public IActionResult Create(int spotId)
        {
            return View(new ReviewCreateViewModel { SpotId = spotId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReviewCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var username = User.Identity!.Name!;

            var user = new User(userId, username, string.Empty, null);
            var review = new Review(0, vm.Rating, vm.Comment, vm.SpotId, user);

            try
            {
                _reviewService.Create(review);
                return RedirectToAction("Detail", "Spot", new { id = vm.SpotId });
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