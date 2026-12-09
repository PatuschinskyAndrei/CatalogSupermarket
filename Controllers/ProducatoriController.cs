using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Controllers
{
    public class ProducatoriController : Controller
    {
        private readonly IProducatorService _producatorService;

        public ProducatoriController(IProducatorService producatorService)
        {
            _producatorService = producatorService;
        }

        public async Task<IActionResult> Index()
        {
            var producatori = await _producatorService.GetTotiProducatoriiAsync();
            return View(producatori);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producator producator)
        {
            if (ModelState.IsValid)
            {
                await _producatorService.CreeazaProducatorAsync(producator);
                return RedirectToAction(nameof(Index));
            }
            return View(producator);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _producatorService.StergeProducatorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}