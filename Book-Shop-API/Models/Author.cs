using System.ComponentModel.DataAnnotations;
using Book_Shop_API.Repositories.IRepositories;

namespace Book_Shop_API.Models
{
    public class Author : ISoftDelete
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        [Required]
        public required string Name { get; set; }
    }
}
