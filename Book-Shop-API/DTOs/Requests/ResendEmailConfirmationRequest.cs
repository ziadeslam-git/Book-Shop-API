using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class ResendEmailConfirmationRequest
    {
        [Required]
        public string EmailOrUserName { get; set; } = string.Empty;
    }
}
