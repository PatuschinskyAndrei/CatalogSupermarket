using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class CategorieService : Service<Categorie>, ICategorieService
    {
        public CategorieService(ICategorieRepository repository) : base(repository) { }
    }
}