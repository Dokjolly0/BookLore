using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Refresh token must not be blank")]
        public required string RefreshToken { get; set; }
    }
}
