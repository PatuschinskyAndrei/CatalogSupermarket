using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogSupermarket.Pages
{
    [Authorize(Policy = "RequireAdministratorRole")]
    public class GestiuneProducatoriModel : PageModel
    {
        private readonly IProducatorService _producatorService;

        public GestiuneProducatoriModel(IProducatorService producatorService)
        {
            _producatorService = producatorService;
            ProducatoriExistenti = new List<Producator>();
            ProducatorNou = new Producator();
        }

        public IEnumerable<Producator> ProducatoriExistenti { get; set; } = new List<Producator>();

        [BindProperty]
        public Producator ProducatorNou { get; set; } = new Producator();

        public async Task OnGetAsync()
        {
            // MODIFICAT: GetToateAsync()
            ProducatoriExistenti = await _producatorService.GetToateAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // MODIFICAT: GetToateAsync()
                ProducatoriExistenti = await _producatorService.GetToateAsync();
                return Page();
            }

            // MODIFICAT: AdaugaAsync()
            await _producatorService.AdaugaAsync(ProducatorNou);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            // MODIFICAT: StergeAsync()
            await _producatorService.StergeAsync(id);
            return RedirectToPage();
        }
    }
}