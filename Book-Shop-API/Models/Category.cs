using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public int DisplayOrder { get; set; }
    }
}
