using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CatalogSupermarket.Data;
using CatalogSupermarket.Models;

namespace CatalogSupermarket.Controllers
{
    public class ProduseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProduseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var produse = await _context.Produse.Include(p => p.Categorie).ToListAsync();
            return View(produse);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produs produs)
        {
            if (ModelState.IsValid)
            {
                _context.Add(produs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(produs);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var produs = await _context.Produse.FirstOrDefaultAsync(m => m.Id == id);
            if (produs == null) return NotFound();

            _context.Produse.Remove(produs);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}