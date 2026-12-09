using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogSupermarket.Repositories
{
    public class ProducatorRepository : IProducatorRepository
    {
        private readonly ApplicationDbContext _context;
        public ProducatorRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Producator>> GetAllAsync() => await _context.Producatori.ToListAsync();
        public async Task<Producator?> GetByIdAsync(int id) => await _context.Producatori.FindAsync(id);
        public async Task AddAsync(Producator producator) { await _context.Producatori.AddAsync(producator); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Producator producator) { _context.Producatori.Update(producator); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var p = await _context.Producatori.FindAsync(id);
            if (p != null) { _context.Producatori.Remove(p); await _context.SaveChangesAsync(); }
        }
    }
}