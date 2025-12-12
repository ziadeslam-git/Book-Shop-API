namespace Book_Shop_API.Repositories.IRepositories
{
    public interface IUnitOfWork
    {
        IBookRepository Book { get; }
        // Add other specific repositories here if needed, e.g. ICategoryRepository
        // ICategoryRepository Category { get; }
        // IAuthorRepository Author { get; }
        IGenericRepository<T> Repository<T>() where T : class;

        Task SaveAsync();
    }
}
