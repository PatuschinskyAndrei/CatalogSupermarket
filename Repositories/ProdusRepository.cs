using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogSupermarket.Repositories
{
    public class ProdusRepository : IProdusRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdusRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produs>> GetAllAsync()
        {
            return await _context.Produse
                .Include(p => p.Categorie)
                .Include(p => p.Producator)
                .ToListAsync();
        }

        public async Task<Produs?> GetByIdAsync(int id)
        {
            return await _context.Produse
                .Include(p => p.Categorie)
                .Include(p => p.Producator)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Produs produs)
        {
            _context.Produse.Add(produs);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Produs produs)
        {
            _context.Produse.Update(produs);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.Produse.FindAsync(id);
            if (p != null)
            {
                _context.Produse.Remove(p);
                await _context.SaveChangesAsync();
            }
        }
    }
}