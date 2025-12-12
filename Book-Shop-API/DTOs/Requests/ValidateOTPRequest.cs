using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class ValidateOTPRequest
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string OTP { get; set; } = string.Empty;
    }
}
