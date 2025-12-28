using BookLore.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class CreateLibraryRequest
    {
        [Required(ErrorMessage = "Library name must not be empty.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Library icon must not be empty.")]
        public required string Icon { get; set; }

        [Required(ErrorMessage = "Library icon type must not be null.")]
        public required IconType IconType { get; set; }

        [Required(ErrorMessage = "Library paths must not be empty.")]
        public required List<LibraryPath> Paths { get; set; }

        public bool Watch { get; set; }
        public LibraryScanMode ScanMode { get; set; }
        public BookFileType DefaultBookFormat { get; set; }
    }
}
