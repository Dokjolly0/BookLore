using BookLore.API.Validations;

namespace BookLore.API.Models.DTOs.Generals
{
    public class CreateBookNoteRequest
    {
        public long Id { get; set; }

        [Null(ErrorMessage = "Field Book ID is required")]
        public required long BookId { get; set; }

        public string? Title { get; set; } 

        [Null(ErrorMessage = "Content is required")]
        public required string Content { get; set; }
    }
}
