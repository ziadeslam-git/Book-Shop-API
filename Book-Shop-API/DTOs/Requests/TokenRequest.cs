using System.ComponentModel.DataAnnotations;

namespace Book_Shop_API.DTOs.Requests
{
    public class TokenRequest
    {
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
