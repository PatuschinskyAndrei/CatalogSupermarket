using CatalogSupermarket.Repositories;

namespace CatalogSupermarket.Services
{
    public class Service<T> : IService<T> where T : class
    {
        protected readonly IRepository<T> _repository;

        public Service(IRepository<T> repository)
        {
            _repository = repository;
        }

        public virtual async Task<IEnumerable<T>> GetToateAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AdaugaAsync(T entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task ActualizeazaAsync(T entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public async Task StergeAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}