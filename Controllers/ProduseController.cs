using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Controllers
{
    public class ProduseController : Controller
    {
        // 1. Înlocuim ApplicationDbContext cu IProdusService (Cerința: 2p)
        private readonly IProdusService _produsService;

        public ProduseController(IProdusService produsService)
        {
            _produsService = produsService;
        }

        // 2. Afișarea listei folosind Serviciul
        public async Task<IActionResult> Index()
        {
            var produse = await _produsService.GetToateProduseleAsync();
            return View(produse);
        }

        public IActionResult Create()
        {
            return View();
        }

        // 3. Crearea folosind Serviciul
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produs produs)
        {
            // ModelState.IsValid verifică adnotările din clasa Model (dacă există)
            if (ModelState.IsValid)
            {
                await _produsService.CreeazaProdusAsync(produs);
                return RedirectToAction(nameof(Index));
            }
            return View(produs);
        }

        // 4. Ștergerea folosind Serviciul
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            await _produsService.StergeProdusAsync(id.Value);
            return RedirectToAction(nameof(Index));
        }
    }
}