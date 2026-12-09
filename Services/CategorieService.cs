using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository _repo;
        public CategorieService(ICategorieRepository repo) => _repo = repo;

        public async Task<IEnumerable<Categorie>> GetToateCategoriileAsync() => await _repo.GetAllAsync();
        public async Task<Categorie?> GetCategorieDupaIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task CreeazaCategorieAsync(Categorie categorie) => await _repo.AddAsync(categorie);
        public async Task StergeCategorieAsync(int id) => await _repo.DeleteAsync(id);
    }
}