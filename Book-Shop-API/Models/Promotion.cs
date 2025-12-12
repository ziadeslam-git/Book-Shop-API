using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.Models
{
    public class Promotion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Title { get; set; }

        public double DiscountPercentage { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
