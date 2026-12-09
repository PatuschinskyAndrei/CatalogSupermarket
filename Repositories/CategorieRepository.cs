using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
namespace CatalogSupermarket.Repositories
{
    public class CategorieRepository : Repository<Categorie>, ICategorieRepository
    {
        public CategorieRepository(ApplicationDbContext context) : base(context) { }
    }
}