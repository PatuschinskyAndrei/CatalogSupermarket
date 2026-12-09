using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using Microsoft.AspNetCore.Authorization;

namespace CatalogSupermarket.Controllers
{
    [Authorize(Roles = "Admin")] // Doar Adminii pot gestiona producătorii
    public class ProducatoriController : Controller
    {
        private readonly IProducatorService _producatorService;

        public ProducatoriController(IProducatorService producatorService)
        {
            _producatorService = producatorService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var producatori = await _producatorService.GetToateAsync();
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
                await _producatorService.AdaugaAsync(producator);
                return RedirectToAction(nameof(Index));
            }
            return View(producator);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _producatorService.StergeAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}