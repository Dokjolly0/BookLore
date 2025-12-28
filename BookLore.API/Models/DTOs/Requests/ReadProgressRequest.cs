using BookLore.API.Models.DTOs.Progress;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class ReadProgressRequest : IValidatableObject
    {
        [Required]
        public required long BookId { get; set; }

        public EpubProgress? EpubProgress { get; set; }
        public PdfProgress? PdfProgress { get; set; }
        public CbxProgress? CbxProgress { get; set; }

        public DateTimeOffset? DateFinished { get; set; }

        // Equivalent of @AssertTrue
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (
                EpubProgress is null &&
                PdfProgress is null &&
                CbxProgress is null &&
                DateFinished is null
            )
            {
                yield return new ValidationResult(
                    "At least one progress field must be provided",
                    [
                    nameof(EpubProgress),
                    nameof(PdfProgress),
                    nameof(CbxProgress),
                    nameof(DateFinished)
                    ]
                );
            }
        }
    }
}
