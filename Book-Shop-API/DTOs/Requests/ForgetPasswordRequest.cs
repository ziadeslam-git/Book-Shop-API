using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class ForgetPasswordRequest
    {
        [Required]
        public string EmailOrUserName { get; set; } = string.Empty;
    }
}
