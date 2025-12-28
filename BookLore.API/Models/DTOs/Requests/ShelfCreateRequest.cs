using BookLore.API.Enums;
using BookLore.API.Validations;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class ShelfCreateRequest
    {
        [Null(ErrorMessage = "Id should be null for creation.")]
        public required long Id { get; set; }

        [NotBlank(ErrorMessage = "Shelf name must not be empty.")]
        public required string Name { get; set; }

        [NotBlank(ErrorMessage = "Shelf icon must not be empty.")]
        public required string Icon { get; set; }

        [Required(ErrorMessage = "Shelf icon type must not be null.")]
        public required IconType IconType { get; set; }
    }
}
