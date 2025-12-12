using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Services.IServices
{
    public interface ICategoryService
    {
        Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request);
        Task<CategoryResponse> UpdateCategoryAsync(CategoryUpdateRequest request);
        Task DeleteCategoryAsync(int id);
        Task<CategoryResponse?> GetCategoryByIdAsync(int id);
        Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync();
    }
}
