using BookLore.API.Enums;
using BookLore.API.Validations;

namespace BookLore.API.Models.DTOs.Generals
{
    public class MagicShelf
    {
        public long Id  { get; set; }

        [NotBlank(ErrorMessage = "Shelf name must not be blank")]
        [Size(Max = 255, ErrorMessage = "Shelf name must not exceed 255 characters")]
        public required string Name  { get; set; }

        [NotBlank(ErrorMessage = "Icon must not be blank")]
        [Size(Max = 64, ErrorMessage = "Icon must not exceed 64 characters")]
        public required string Icon  { get; set; }

        public IconType IconType  { get; set; }

        [Null(ErrorMessage = "Filter JSON must not be null")]
        [Size(Min = 2, ErrorMessage = "Filter JSON must not be empty")]
        public required string FilterJson  { get; set; }

        public bool IsPublic { get; set; }
    }
}
