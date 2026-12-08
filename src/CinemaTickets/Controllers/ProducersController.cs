using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class ProducersController : Controller
    {
        private readonly IProducersService _service;

        public ProducersController(IProducersService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var all = await _service.GetAll();
            return View(all);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,ProfilePictureURL,Bio")] Producer producer)
        {
            if (!ModelState.IsValid)
            {
                return View(producer);
            }

            await _service.Add(producer);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var details = await _service.GetById(id);
            if (details == null) { return View("NotFound"); }
            return View(details);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var details = await _service.GetById(id);
            if (details == null) { return View("NotFound"); }
            return View(details);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,ProfilePictureURL,Bio")] Producer producer)
        {
            if (id != producer.Id)
            {
                return View("NotFound");
            }

            if (!ModelState.IsValid)
            {
                return View(producer);
            }

            await _service.Update(id, producer);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var details = await _service.GetById(id);
            if (details == null) { return View("NotFound"); }
            return View(details);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _service.Delete(id);
            if (!deleted) { return View("NotFound"); }
            return RedirectToAction(nameof(Index));
        }
    }
}
