using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Services.IServices
{
    public interface IAuthorService
    {
        Task<AuthorResponse> CreateAuthorAsync(AuthorCreateRequest request);
        Task<AuthorResponse> UpdateAuthorAsync(AuthorUpdateRequest request);
        Task DeleteAuthorAsync(int id);
        Task<AuthorResponse?> GetAuthorByIdAsync(int id);
        Task<IEnumerable<AuthorResponse>> GetAllAuthorsAsync();
    }
}
