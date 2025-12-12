using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;
using Book_Shop_API.Services.IServices;
using Mapster;
using System.Linq.Expressions;
using Microsoft.Extensions.Caching.Memory;

namespace Book_Shop_API.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public BookService(IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<BookResponse> CreateBookAsync(BookCreateRequest request)
        {
            var book = request.Adapt<Book>();
            // Handle image logic if needed, currently just assuming URL string is passed.

            await _unitOfWork.Book.CreateAsync(book);
            await _unitOfWork.SaveAsync();

            return await GetBookResponseWithDetails(book.Id);
        }

        public async Task<BookResponse> UpdateBookAsync(BookUpdateRequest request)
        {
            var book = await _unitOfWork.Book.GetAsync(u => u.Id == request.Id);
            if (book == null)
            {
                throw new KeyNotFoundException($"Book with Id {request.Id} not found");
            }

            request.Adapt(book); // Update properties
            await _unitOfWork.Book.UpdateAsync(book);
            await _unitOfWork.SaveAsync();

            return await GetBookResponseWithDetails(book.Id);
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _unitOfWork.Book.GetAsync(u => u.Id == id);
            if (book != null)
            {
                await _unitOfWork.Book.RemoveAsync(book);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<BookResponse?> GetBookByIdAsync(int id)
        {
            return await GetBookResponseWithDetails(id);
        }

        public async Task<PagedResponse<BookResponse>> GetAllBooksAsync(BookFilterRequest filterRequest)
        {
            // Generate cache key based on filter
            string cacheKey = $"books_{filterRequest.Title}_{filterRequest.ISBN}_{filterRequest.AuthorId}_{filterRequest.CategoryId}_{filterRequest.PageNumber}_{filterRequest.PageSize}";

            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

                Expression<Func<Book, bool>> filter = x =>
                   (string.IsNullOrEmpty(filterRequest.Title) || x.Name.Contains(filterRequest.Title)) &&
                   (!filterRequest.MinPrice.HasValue || (double)x.Price >= filterRequest.MinPrice) &&
                   (!filterRequest.MaxPrice.HasValue || (double)x.Price <= filterRequest.MaxPrice) &&
                   (!filterRequest.AuthorId.HasValue || x.AuthorId == filterRequest.AuthorId) &&
                   (!filterRequest.CategoryId.HasValue || x.CategoryId == filterRequest.CategoryId);

                var pagedBooks = await _unitOfWork.Book.GetAllPagedAsync(
                    filter: filter,
                    includeProperties: "Author,Category,Promotion",
                    pageNumber: filterRequest.PageNumber,
                    pageSize: filterRequest.PageSize,
                    sortBy: filterRequest.SortBy,
                    isDescending: filterRequest.IsDescending
                );

                var responseData = pagedBooks.Data.Select(b => MapBookToResponse(b)).ToList();

                return new PagedResponse<BookResponse>(responseData, pagedBooks.PageNumber, pagedBooks.PageSize, pagedBooks.TotalRecords);
            }) ?? new PagedResponse<BookResponse>(new List<BookResponse>(), 0, 0, 0);
        }

        public async Task AssignPromotionToBookAsync(int bookId, int promotionId)
        {
            var book = await _unitOfWork.Book.GetAsync(u => u.Id == bookId);
            if (book == null) throw new KeyNotFoundException("Book not found");

            // Verify promotion exists?
            var promo = await _unitOfWork.Repository<Promotion>().GetAsync(u => u.Id == promotionId);
            if (promo == null) throw new KeyNotFoundException("Promotion not found");

            book.PromotionId = promotionId;
            await _unitOfWork.Book.UpdateAsync(book);
            await _unitOfWork.SaveAsync();
        }

        public async Task RemovePromotionFromBookAsync(int bookId)
        {
            var book = await _unitOfWork.Book.GetAsync(u => u.Id == bookId);
            if (book == null) throw new KeyNotFoundException("Book not found");

            book.PromotionId = null;
            await _unitOfWork.Book.UpdateAsync(book);
            await _unitOfWork.SaveAsync();
        }

        private async Task<BookResponse> GetBookResponseWithDetails(int id)
        {
            var book = await _unitOfWork.Book.GetAsync(u => u.Id == id, includeProperties: "Author,Category,Promotion");
            if (book == null) throw new KeyNotFoundException("Book not found");
            return MapBookToResponse(book);
        }

        private BookResponse MapBookToResponse(Book book)
        {
            var response = book.Adapt<BookResponse>();
            response.Title = book.Name; // Map Name to Title
            // ISBN missing
            response.AuthorName = book.Author?.Name ?? "";
            response.CategoryName = book.Category?.Name ?? "";

            if (book.Promotion != null && book.Promotion.EndDate >= DateTime.UtcNow && book.Promotion.StartDate <= DateTime.UtcNow)
            {
                var discount = (double)book.Price * (book.Promotion.DiscountPercentage / 100);
                response.DiscountedPrice = (double)book.Price - discount;
            }

            return response;
        }
    }
}
