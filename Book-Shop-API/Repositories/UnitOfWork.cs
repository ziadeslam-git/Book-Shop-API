using Book_Shop_API.Data;
using Book_Shop_API.Repositories.IRepositories;
using System.Collections;

namespace Book_Shop_API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private Hashtable _repositories;

        public IBookRepository Book { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Book = new BookRepository(_context);
            _repositories = new Hashtable();
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            if (_repositories == null)
                _repositories = new Hashtable();

            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _context);

                if (repositoryInstance == null)
                {
                    throw new InvalidOperationException($"Could not instantiate repository for type {typeof(T).Name}");
                }
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<T>)_repositories[type]!;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
