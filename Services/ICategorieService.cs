using CatalogSupermarket.Models;

namespace CatalogSupermarket.Services
{
    public interface ICategorieService
    {
        Task<IEnumerable<Categorie>> GetToateCategoriileAsync();
        Task<Categorie?> GetCategorieDupaIdAsync(int id);
        Task CreeazaCategorieAsync(Categorie categorie);
        Task StergeCategorieAsync(int id);
    }
}