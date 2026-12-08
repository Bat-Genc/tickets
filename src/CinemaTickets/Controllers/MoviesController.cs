using cinemaTickets.Data.Services;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;

        public MoviesController(IMoviesService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var allMovies = await _service.GetAll();
            return View(allMovies);
        }

        public async Task<IActionResult> Filter(string? searchString)
        {
            var filtered = await _service.Filter(searchString);
            return View("Index", filtered);
        }

        // GET: Movies/Details/1
        public async Task<IActionResult> Details(int id)
        {
            var movieDetail = await _service.GetById(id);
            if (movieDetail == null) { return View("NotFound"); }
            return View(movieDetail);
        }
    }
}
