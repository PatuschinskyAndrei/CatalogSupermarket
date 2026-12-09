using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogSupermarket.Repositories
{
    public class ProdusRepository : Repository<Produs>, IProdusRepository
    {
        public ProdusRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IEnumerable<Produs>> GetAllAsync()
        {
            return await _context.Produse
                .Include(p => p.Categorie)
                .Include(p => p.Producator)
                .ToListAsync();
        }
    }
}