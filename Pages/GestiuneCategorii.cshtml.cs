using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Pages
{
    public class GestiuneCategoriiModel : PageModel
    {
        private readonly ICategorieService _categorieService;

        public GestiuneCategoriiModel(ICategorieService categorieService)
        {
            _categorieService = categorieService;
            CategoriiExistente = new List<Categorie>();
            CategorieNoua = new Categorie();
        }

        public IEnumerable<Categorie> CategoriiExistente { get; set; } = new List<Categorie>();

        [BindProperty]
        public Categorie CategorieNoua { get; set; } = new Categorie();

        public async Task OnGetAsync()
        {
            CategoriiExistente = await _categorieService.GetToateCategoriileAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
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