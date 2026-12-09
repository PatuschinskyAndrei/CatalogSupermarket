using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using CatalogSupermarket.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogSupermarket.Pages
{
    [Authorize(Policy = "RequireAdministratorRole")]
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

            await _produsService.AdaugaAsync(ProdusNou);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _produsService.StergeAsync(id);
            return RedirectToPage();
        }

        private async Task IncarcaDateAsync()
        {
            Produse = await _produsService.GetToateAsync();
            CategoriiExistente = await _categorieService.GetToateAsync();
            ProducatoriExistenti = await _producatorService.GetToateAsync();
        }
    }
}