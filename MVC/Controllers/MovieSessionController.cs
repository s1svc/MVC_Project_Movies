using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    [Authorize]
    public class MovieSessionController : Controller
    {
        private readonly MovieSessionService _movieSessionService;

        public MovieSessionController(MovieSessionService movieSessionService)
        {
            _movieSessionService = movieSessionService;
        }

        public IActionResult Index() => View(_movieSessionService.Get());

        public IActionResult Clear()
        {
            _movieSessionService.Clear();
            TempData["Message"] = "All temporary movies cleared.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Remove(int movieId)
        {
            _movieSessionService.Remove(movieId);
            TempData["Message"] = "Temporary movie removed.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Add(int movieId)
        {
            _movieSessionService.Add(movieId);
            TempData["Message"] = "Temporary movie added.";
            return RedirectToAction("Index", "Movies");
        }
    }
}
