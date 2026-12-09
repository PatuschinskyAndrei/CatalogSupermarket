using CatalogSupermarket.Models;

namespace CatalogSupermarket.Services
{
    public interface IProducatorService
    {
        Task<IEnumerable<Producator>> GetTotiProducatoriiAsync();
        Task<Producator?> GetProducatorDupaIdAsync(int id);
        Task CreeazaProducatorAsync(Producator producator);
        Task StergeProducatorAsync(int id);
    }
}