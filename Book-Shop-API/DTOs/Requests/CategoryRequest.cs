using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class CategoryCreateRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class CategoryUpdateRequest
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
