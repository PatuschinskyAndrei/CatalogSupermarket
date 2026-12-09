using CatalogSupermarket.Models;

namespace CatalogSupermarket.Services
{
    public interface IProdusService
    {
        Task<IEnumerable<Produs>> GetToateProduseleAsync();
        Task<Produs> GetProdusDupaIdAsync(int id);
        Task CreeazaProdusAsync(Produs produs);
        Task ActualizeazaProdusAsync(Produs produs);
        Task StergeProdusAsync(int id);
    }
}