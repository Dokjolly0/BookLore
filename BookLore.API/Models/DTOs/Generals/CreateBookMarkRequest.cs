using BookLore.API.Validations;

namespace BookLore.API.Models.DTOs.Generals
{
    public class CreateBookMarkRequest
    {
        [Null(ErrorMessage = "Field BookId is required.")]
        public required long BookId { get; set; }

        [Null(ErrorMessage = "Field Cfi is required.")]
        public required string Cfi  { get; set; }

        public string? Title { get; set; }
    }
}
