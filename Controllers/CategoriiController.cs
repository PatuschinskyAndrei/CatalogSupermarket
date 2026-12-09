using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Controllers
{
    public class CategoriiController : Controller
    {
        private readonly ICategorieService _categorieService;

        public CategoriiController(ICategorieService categorieService)
        {
            _categorieService = categorieService;
        }

        // Afișează lista simplă (dacă mai folosești pagina Index separat)
        public async Task<IActionResult> Index()
        {
            var categorii = await _categorieService.GetToateCategoriileAsync();
            return View(categorii);
        }

        // MODIFICAT: Încarcă lista de categorii pentru a fi afișată lângă formular
        public async Task<IActionResult> Create()
        {
            // Luăm datele reale din baza de date prin Service
            var listaCategorii = await _categorieService.GetToateCategoriileAsync();

            // Le punem în "curierul" ViewBag pentru a le trimite la pagină
            ViewBag.CategoriiExistente = listaCategorii;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                await _categorieService.CreeazaCategorieAsync(categorie);

                // Opțional: Te poți întoarce la Index sau rămâne pe Create 
                // pentru a vedea lista actualizată imediat
                return RedirectToAction(nameof(Create));
            }

            // Dacă datele nu sunt valide, trebuie să reîncărcăm lista pentru a nu primi eroare în View
            ViewBag.CategoriiExistente = await _categorieService.GetToateCategoriileAsync();
            return View(categorie);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _categorieService.StergeCategorieAsync(id);

            // Te trimite înapoi la pagina de Create (unde ai formularul + lista)
            return RedirectToAction(nameof(Create));
        }
    }
}