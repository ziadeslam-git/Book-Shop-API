using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;
using Book_Shop_API.Services.IServices;
using Mapster;

namespace Book_Shop_API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request)
        {
            var category = request.Adapt<Category>();
            await _unitOfWork.Repository<Category>().CreateAsync(category);
            await _unitOfWork.SaveAsync();
            return category.Adapt<CategoryResponse>();
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(CategoryUpdateRequest request)
        {
            var category = await _unitOfWork.Repository<Category>().GetAsync(u => u.Id == request.Id, tracked: true);
            if (category == null) throw new KeyNotFoundException("Category not found");

            request.Adapt(category);
            await _unitOfWork.SaveAsync();
            return category.Adapt<CategoryResponse>();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Repository<Category>().GetAsync(u => u.Id == id);
            if (category != null)
            {
                await _unitOfWork.Repository<Category>().RemoveAsync(category);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Repository<Category>().GetAllAsync(null, null); // Explicit arguments to avoid ambiguity if any
                                                                                               // Actually GetAllAsync signature is (filter, includeProperties).

            // Sorting by DisplayOrder logic? 
            // My GenericRepo has GetAllPagedAsync for sorting, or I can sort in memory for small lists.
            // Requirement Step 14 initialized DisplayOrder. I should probably sort by it.
            var list = await _unitOfWork.Repository<Category>().GetAllAsync();
            return list.OrderBy(c => c.DisplayOrder).Adapt<IEnumerable<CategoryResponse>>();
        }

        public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Repository<Category>().GetAsync(u => u.Id == id);
            return category?.Adapt<CategoryResponse>();
        }
    }
}
