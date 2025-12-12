using Book_Shop_API.Data;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;

namespace Book_Shop_API.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task UpdateAsync(Book entity)
        {
            _context.Books.Update(entity);
            // We usually don't save changes here in UnitOfWork pattern, but Update method might imply tracking update.
            // EF Core tracks it, UnitOfWork.SaveAsync() will commit it.
            await Task.CompletedTask;
        }
    }
}
