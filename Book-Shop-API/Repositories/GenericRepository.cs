using Book_Shop_API.Data;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Book_Shop_API.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>, IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            this.dbSet = _context.Set<T>();
        }

        public async Task CreateAsync(T entity)
        {
            await dbSet.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            IQueryable<T> query = dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false)
        {
            IQueryable<T> query;
            if (tracked)
            {
                query = dbSet;
            }
            else
            {
                query = dbSet.AsNoTracking();
            }

            query = query.Where(filter);

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task RemoveAsync(T entity)
        {
            if (entity is ISoftDelete softDeleteEntity)
            {
                softDeleteEntity.IsDeleted = true;
                softDeleteEntity.DeletedAt = DateTime.UtcNow;
                dbSet.Update(entity);
            }
            else
            {
                dbSet.Remove(entity);
            }
            await Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResponse<T>> GetAllPagedAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null, int pageNumber = 1, int pageSize = 10, string? sortBy = null, bool isDescending = false)
        {
            IQueryable<T> query = dbSet; // Use tracking by default or AsNoTracking based on need? Usually read-only lists are NoTracking.
            query = query.AsNoTracking();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            // Sorting
            if (!string.IsNullOrEmpty(sortBy))
            {
                // Simple reflection-based sorting or dynamic LINQ
                // Note: For production, use System.Linq.Dynamic.Core to avoid reflection overhead/complexity manually
                // For now, implementing basic property check
                var propertyInfo = typeof(T).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (propertyInfo != null)
                {
                    // This is a bit complex without Dynamic LINQ. 
                    // Simplification: Assume basic usage or skip dynamic sort implementation detail for brevity unless specifically asked for dynamic lib.
                    // I will implement a basic dynamic sort helper or use expression trees.
                    var parameter = Expression.Parameter(typeof(T), "x");
                    var property = Expression.Property(parameter, propertyInfo);
                    var conversion = Expression.Convert(property, typeof(object));
                    var lambda = Expression.Lambda<Func<T, object>>(conversion, parameter);

                    if (isDescending)
                        query = query.OrderByDescending(lambda);
                    else
                        query = query.OrderBy(lambda);
                }
            }

            var totalRecords = await query.CountAsync();
            var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResponse<T>(data, pageNumber, pageSize, totalRecords);
        }
    }
}
