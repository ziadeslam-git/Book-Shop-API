using System.Linq.Expressions;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Repositories.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
        Task<T?> GetAsync(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false);
        Task CreateAsync(T entity);
        Task RemoveAsync(T entity);

        // New features for Step 8
        Task<PagedResponse<T>> GetAllPagedAsync(
            Expression<Func<T, bool>>? filter = null,
            string? includeProperties = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = null,
            bool isDescending = false
        );
    }
}
