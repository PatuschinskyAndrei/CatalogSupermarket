using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class ProdusService : Service<Produs>, IProdusService
    {
        public ProdusService(IProdusRepository repository) : base(repository) { }
    }
}