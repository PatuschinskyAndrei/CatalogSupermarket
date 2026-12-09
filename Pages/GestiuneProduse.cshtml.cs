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

        // Aceste liste vor fi folosite pentru "sugestii" (dropdown-uri)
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

            await _produsService.CreeazaProdusAsync(ProdusNou);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _produsService.StergeProdusAsync(id);
            return RedirectToPage();
        }

        // Metodă helper pentru a umple listele de sugestii
        private async Task IncarcaDateAsync()
        {
            Produse = await _produsService.GetToateProduseleAsync();
            CategoriiExistente = await _categorieService.GetToateCategoriileAsync();
            ProducatoriExistenti = await _producatorService.GetTotiProducatoriiAsync();
        }
    }
}