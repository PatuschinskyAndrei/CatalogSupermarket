using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class ProducatorService : IProducatorService
    {
        private readonly IProducatorRepository _repo;
        public ProducatorService(IProducatorRepository repo) => _repo = repo;

        public async Task<IEnumerable<Producator>> GetTotiProducatoriiAsync() => await _repo.GetAllAsync();
        public async Task<Producator?> GetProducatorDupaIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task CreeazaProducatorAsync(Producator producator) => await _repo.AddAsync(producator);
        public async Task StergeProducatorAsync(int id) => await _repo.DeleteAsync(id);
    }
}