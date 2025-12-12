using Book_Shop_API.Models;

namespace Book_Shop_API.Repositories.IRepositories
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task UpdateAsync(Book entity);
    }
}
