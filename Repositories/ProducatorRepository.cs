using CatalogSupermarket.Data;
using CatalogSupermarket.Models;
namespace CatalogSupermarket.Repositories
{
    public class ProducatorRepository : Repository<Producator>, IProducatorRepository
    {
        public ProducatorRepository(ApplicationDbContext context) : base(context) { }
    }
}