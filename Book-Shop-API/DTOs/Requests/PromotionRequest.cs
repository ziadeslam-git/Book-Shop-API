using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class PromotionCreateRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public double DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class PromotionUpdateRequest
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public double DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
