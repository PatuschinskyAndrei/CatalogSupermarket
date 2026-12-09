namespace CatalogSupermarket.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id); // Adăugat ? pentru nullability
        Task AddAsync(T entity);
        Task UpdateAsync(T entity); // Adăugat pentru a satisface interfața
        Task DeleteAsync(int id);
    }
}