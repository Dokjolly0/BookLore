using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class CreateEmailRecipientRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(255, ErrorMessage = "Email length must not exceed 255 characters")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name length must not exceed 100 characters")]
        public required string Name { get; set; }

        public bool DefaultRecipient { get; set; }
    }
}
