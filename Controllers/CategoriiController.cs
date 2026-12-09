using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using Microsoft.AspNetCore.Authorization;

namespace CatalogSupermarket.Controllers
{
    [Authorize(Roles = "Admin")] // Doar Adminii pot gestiona categoriile
    public class CategoriiController : Controller
    {
        private readonly ICategorieService _categorieService;

        public CategoriiController(ICategorieService categorieService)
        {
            _categorieService = categorieService;
        }

        [AllowAnonymous] // Oricine poate vedea lista de categorii (dacă e nevoie)
        public async Task<IActionResult> Index()
        {
            var categorii = await _categorieService.GetToateAsync();
            return View(categorii);
        }

        public async Task<IActionResult> Create()
        {
            var listaCategorii = await _categorieService.GetToateAsync();
            ViewBag.CategoriiExistente = listaCategorii;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                await _categorieService.AdaugaAsync(categorie);
                return RedirectToAction(nameof(Create));
            }
            ViewBag.CategoriiExistente = await _categorieService.GetToateAsync();
            return View(categorie);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _categorieService.StergeAsync(id);
            return RedirectToAction(nameof(Create));
        }
    }
}