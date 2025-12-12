using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class BookCreateRequest
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string ISBN { get; set; } = string.Empty;
        [Required]
        public double Price { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class BookUpdateRequest
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string ISBN { get; set; } = string.Empty;
        [Required]
        public double Price { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class BookFilterRequest
    {
        public string? Title { get; set; }
        public string? ISBN { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public int? AuthorId { get; set; }
        public int? CategoryId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; }
    }
}
