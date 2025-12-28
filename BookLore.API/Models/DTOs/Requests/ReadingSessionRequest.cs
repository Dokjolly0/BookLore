using BookLore.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class ReadingSessionRequest
    {
        [Required]
        public required long BookId { get; set; }

        public BookFileType? BookType { get; set; }

        [Required]
        public required DateTimeOffset StartTime { get; set; }

        [Required]
        public required DateTimeOffset EndTime { get; set; }

        [Required]
        public required int DurationSeconds { get; set; }

        [Required]
        public required float StartProgress { get; set; }

        [Required]
        public required float EndProgress { get; set; }

        [Required]
        public required float ProgressDelta { get; set; }

        [Required]
        public required string StartLocation { get; set; }

        [Required]
        public required string EndLocation { get; set; }
    }
}
