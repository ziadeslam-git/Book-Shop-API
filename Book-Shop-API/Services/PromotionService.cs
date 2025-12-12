using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;
using Book_Shop_API.Services.IServices;
using Mapster;
using System.Linq.Expressions;

namespace Book_Shop_API.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PromotionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PromotionResponse> CreatePromotionAsync(PromotionCreateRequest request)
        {
            var promotion = request.Adapt<Promotion>();
            promotion.Title = request.Name; // Map Name to Title
            promotion.DiscountPercentage = request.DiscountPercent;

            await _unitOfWork.Repository<Promotion>().CreateAsync(promotion);
            await _unitOfWork.SaveAsync();

            return promotion.Adapt<PromotionResponse>();
        }

        public async Task<PromotionResponse> UpdatePromotionAsync(PromotionUpdateRequest request)
        {
            await UpdatePromoInternal(request);
            return await GetPromotionByIdAsync(request.Id) ?? throw new Exception("Error retrieving updated promotion");
        }

        // Re-implementing Update logic correctly inside the method since I can't call GetAsync twice easily to update.
        // Or I should use a specific method.
        // Let's fix the Update Logic above. Use tracked: true.

        public async Task DeletePromotionAsync(int id)
        {
            var promotion = await _unitOfWork.Repository<Promotion>().GetAsync(u => u.Id == id);
            if (promotion != null)
            {
                await _unitOfWork.Repository<Promotion>().RemoveAsync(promotion);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<IEnumerable<PromotionResponse>> GetActivePromotionsAsync()
        {
            var promotions = await _unitOfWork.Repository<Promotion>().GetAllAsync(x => x.EndDate >= DateTime.UtcNow && x.StartDate <= DateTime.UtcNow);
            return promotions.Adapt<IEnumerable<PromotionResponse>>();
        }

        public async Task<IEnumerable<PromotionResponse>> GetAllPromotionsAsync()
        {
            var promotions = await _unitOfWork.Repository<Promotion>().GetAllAsync();
            return promotions.Adapt<IEnumerable<PromotionResponse>>();
        }

        public async Task<IEnumerable<BookResponse>> GetBooksWithPromotionAsync(int promotionId)
        {
            // Get Books with this promotion
            var books = await _unitOfWork.Book.GetAllAsync(x => x.PromotionId == promotionId, includeProperties: "Author,Category,Promotion");
            return books.Adapt<IEnumerable<BookResponse>>();
        }

        public async Task<PromotionResponse?> GetPromotionByIdAsync(int id)
        {
            var promotion = await _unitOfWork.Repository<Promotion>().GetAsync(u => u.Id == id);
            return promotion?.Adapt<PromotionResponse>();
        }

        // Correction for Update:
        private async Task UpdatePromoInternal(PromotionUpdateRequest request)
        {
            var promotion = await _unitOfWork.Repository<Promotion>().GetAsync(u => u.Id == request.Id, tracked: true);
            if (promotion == null) throw new KeyNotFoundException("Promotion not found");

            promotion.Title = request.Name;
            promotion.DiscountPercentage = request.DiscountPercent;
            promotion.StartDate = request.StartDate;
            promotion.EndDate = request.EndDate;

            await _unitOfWork.SaveAsync();
        }
    }
}
