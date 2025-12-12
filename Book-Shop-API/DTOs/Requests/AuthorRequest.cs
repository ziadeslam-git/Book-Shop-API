using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class AuthorCreateRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
    }

    public class AuthorUpdateRequest
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
    }
}
