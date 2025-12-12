using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Services.IServices
{
    public interface IPromotionService
    {
        Task<PromotionResponse> CreatePromotionAsync(PromotionCreateRequest request);
        Task<PromotionResponse> UpdatePromotionAsync(PromotionUpdateRequest request);
        Task DeletePromotionAsync(int id);
        Task<PromotionResponse?> GetPromotionByIdAsync(int id);
        Task<IEnumerable<PromotionResponse>> GetAllPromotionsAsync();
        Task<IEnumerable<PromotionResponse>> GetActivePromotionsAsync();
        Task<IEnumerable<BookResponse>> GetBooksWithPromotionAsync(int promotionId);
    }
}
