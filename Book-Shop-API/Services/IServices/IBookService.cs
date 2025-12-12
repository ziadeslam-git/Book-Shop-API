using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Services.IServices
{
    public interface IBookService
    {
        Task<BookResponse> CreateBookAsync(BookCreateRequest request);
        Task<BookResponse> UpdateBookAsync(BookUpdateRequest request);
        Task DeleteBookAsync(int id);
        Task<BookResponse?> GetBookByIdAsync(int id);
        Task<PagedResponse<BookResponse>> GetAllBooksAsync(BookFilterRequest filterRequest);
        Task AssignPromotionToBookAsync(int bookId, int promotionId);
        Task RemovePromotionFromBookAsync(int bookId);
    }
}
