using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogSupermarket.Repositories
{
    public class CategorieRepository : ICategorieRepository
    {
        private readonly ApplicationDbContext _context;
        public CategorieRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Categorie>> GetAllAsync() => await _context.Categorii.ToListAsync();
        public async Task<Categorie?> GetByIdAsync(int id) => await _context.Categorii.FindAsync(id);
        public async Task AddAsync(Categorie categorie) { await _context.Categorii.AddAsync(categorie); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Categorie categorie) { _context.Categorii.Update(categorie); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var c = await _context.Categorii.FindAsync(id);
            if (c != null) { _context.Categorii.Remove(c); await _context.SaveChangesAsync(); }
        }
    }
}