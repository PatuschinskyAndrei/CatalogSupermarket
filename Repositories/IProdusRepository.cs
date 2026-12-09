using CatalogSupermarket.Models;

namespace CatalogSupermarket.Repositories
{
    public interface IProdusRepository
    {
        Task<IEnumerable<Produs>> GetAllAsync();
        Task<Produs?> GetByIdAsync(int id);
        Task AddAsync(Produs produs);
        Task UpdateAsync(Produs produs);
        Task DeleteAsync(int id);
    }
}