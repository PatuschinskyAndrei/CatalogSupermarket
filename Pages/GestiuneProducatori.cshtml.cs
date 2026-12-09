using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;

namespace CatalogSupermarket.Pages
{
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
            ProducatoriExistenti = await _producatorService.GetTotiProducatoriiAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ProducatoriExistenti = await _producatorService.GetTotiProducatoriiAsync();
                return Page();
            }

            await _producatorService.CreeazaProducatorAsync(ProducatorNou);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _producatorService.StergeProducatorAsync(id);
            return RedirectToPage();
        }
    }
}