using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class ProducatorService : Service<Producator>, IProducatorService
    {
        public ProducatorService(IProducatorRepository repository) : base(repository) { }
    }
}