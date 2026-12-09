using CatalogSupermarket.Models;
using CatalogSupermarket.Repositories;

public interface IProdusService
{
    Task<IEnumerable<Produs>> GetToateProduseleAsync();
    Task<Produs?> GetProdusDupaIdAsync(int id);
    Task CreeazaProdusAsync(Produs produs);
    Task ActualizeazaProdusAsync(Produs produs);
    Task StergeProdusAsync(int id);
}

public class ProdusService : IProdusService
{
    private readonly IProdusRepository _produsRepo;
    public ProdusService(IProdusRepository produsRepo) => _produsRepo = produsRepo;

    public Task<IEnumerable<Produs>> GetToateProduseleAsync() => _produsRepo.GetAllAsync();
    public Task<Produs?> GetProdusDupaIdAsync(int id) => _produsRepo.GetByIdAsync(id);
    public Task CreeazaProdusAsync(Produs produs) => _produsRepo.AddAsync(produs);
    public Task ActualizeazaProdusAsync(Produs produs) => _produsRepo.UpdateAsync(produs);
    public Task StergeProdusAsync(int id) => _produsRepo.DeleteAsync(id);
}