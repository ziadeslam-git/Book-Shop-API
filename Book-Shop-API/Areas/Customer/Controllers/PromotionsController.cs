using Book_Shop_API.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Book_Shop_API.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Route("api/customer/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetActivePromotions()
        {
            var result = await _promotionService.GetActivePromotionsAsync();
            return Ok(result);
        }

        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetBooksWithPromotion(int id)
        {
            var result = await _promotionService.GetBooksWithPromotionAsync(id);
            return Ok(result);
        }
    }
}
