using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class SendBookByEmailRequest
    {
        [Required(ErrorMessage = "Refresh token must not be blank")]
        public required long BookId { get; set; }

        [Required(ErrorMessage = "Provider ID cannot be null")]
        public required long ProviderId { get; set; }

        [Required(ErrorMessage = "Recipient ID cannot be null")]
        public required long RecipientId { get; set; }
    }
}
