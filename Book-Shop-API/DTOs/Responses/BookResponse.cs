namespace Book_Shop_API.DTOs.Responses
{
    public class BookResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public double Price { get; set; }

        // Navigation properties simplified
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public double? DiscountedPrice { get; set; }
    }
}
