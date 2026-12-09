using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Pages
{
    public class CategoriiModel : PageModel
    {
        private readonly ICategorieService _categorieService;

        public CategoriiModel(ICategorieService categorieService)
        {
            _categorieService = categorieService;
            // Inițializăm proprietățile pentru a evita erorile de tip "non-nullable"
            CategoriiExistente = new List<Categorie>();
            CategorieNoua = new Categorie();
        }

        // Adăugăm = default! sau new List<Categorie>() pentru a liniști compilatorul
        public IEnumerable<Categorie> CategoriiExistente { get; set; } = new List<Categorie>();

        [BindProperty]
        public Categorie CategorieNoua { get; set; } = new Categorie();

        public async Task OnGetAsync()
        {
            CategoriiExistente = await _categorieService.GetToateCategoriileAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Verificăm dacă modelul e valid (ignoram validările de navigare dacă e cazul)
            if (!ModelState.IsValid)
            {
                CategoriiExistente = await _categorieService.GetToateCategoriileAsync();
                return Page();
            }

            await _categorieService.CreeazaCategorieAsync(CategorieNoua);

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _categorieService.StergeCategorieAsync(id);
            return RedirectToPage();
        }
    }
}