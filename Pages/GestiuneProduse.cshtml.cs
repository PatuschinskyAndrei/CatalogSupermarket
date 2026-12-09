using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CatalogSupermarket.Pages
{
    public class GestiuneProduseModel : PageModel
    {
        private readonly IProdusService _produsService;
        private readonly ICategorieService _categorieService;
        private readonly IProducatorService _producatorService;

        public GestiuneProduseModel(IProdusService produsService, ICategorieService categorieService, IProducatorService producatorService)
        {
            _produsService = produsService;
            _categorieService = categorieService;
            _producatorService = producatorService;
        }

        [BindProperty]
        public Produs ProdusNou { get; set; } = new Produs();

        public IEnumerable<Produs> Produse { get; set; } = new List<Produs>();
        public IEnumerable<Categorie> CategoriiExistente { get; set; } = new List<Categorie>();
        public IEnumerable<Producator> ProducatoriExistenti { get; set; } = new List<Producator>();

        public async Task OnGetAsync()
        {
            await IncarcaDateAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await IncarcaDateAsync();
                return Page();
            }

            // MODIFICAT: AdaugaAsync în loc de AddAsync
            await _produsService.AdaugaAsync(ProdusNou);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            // MODIFICAT: StergeAsync în loc de DeleteAsync
            await _produsService.StergeAsync(id);
            return RedirectToPage();
        }

        private async Task IncarcaDateAsync()
        {
            // MODIFICAT: GetToateAsync în loc de GetAllAsync
            Produse = await _produsService.GetToateAsync();
            CategoriiExistente = await _categorieService.GetToateAsync();
            ProducatoriExistenti = await _producatorService.GetToateAsync();
        }
    }
}