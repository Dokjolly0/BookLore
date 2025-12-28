using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class FieldLockRequest
    {
        [Required(ErrorMessage = "Book ID must not be null")]
        public required long BookId { get; set; }

        [Required(ErrorMessage = "Field must not be null")]
        public required string Field { get; set; }

        public bool IsLocked { get; set; }
    }
}
