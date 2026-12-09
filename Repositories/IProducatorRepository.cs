using CatalogSupermarket.Models;

namespace CatalogSupermarket.Repositories
{
    public interface IProducatorRepository
    {
        Task<IEnumerable<Producator>> GetAllAsync();
        Task<Producator?> GetByIdAsync(int id);
        Task AddAsync(Producator producator);
        Task UpdateAsync(Producator producator);
        Task DeleteAsync(int id);
    }
}