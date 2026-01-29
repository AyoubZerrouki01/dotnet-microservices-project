using System.Collections.Generic;
using System.Threading.Tasks;

namespace LaboProject.Repositories
{
    // Generic repository interface
    public interface IBaseRepository<T, K> where T : class
    {
        Task<IEnumerable<T>> FindAllAsync();
        Task<T> FindByIdAsync(K id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> RemoveAsync(K id);

        IQueryable<T> Query { get; }
    }
}
