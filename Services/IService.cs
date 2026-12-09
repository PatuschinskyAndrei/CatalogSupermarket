namespace CatalogSupermarket.Services
{
    public interface IService<T> where T : class
    {
        Task<IEnumerable<T>> GetToateAsync();
        Task<T?> GetByIdAsync(int id);
        Task AdaugaAsync(T entity);
        Task ActualizeazaAsync(T entity);
        Task StergeAsync(int id);
    }
}