namespace Book_Shop_API.DTOs.Responses
{
    public class PromotionResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}
