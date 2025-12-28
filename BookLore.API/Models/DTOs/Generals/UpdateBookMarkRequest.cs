using BookLore.API.Validations;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace BookLore.API.Models.DTOs.Generals
{
    public class UpdateBookMarkRequest
    {
        [Size(Max = 255, ErrorMessage = "Title must not exceed 255 characters")]
        public string? Title { get; set; }

        [Size(Max = 500, ErrorMessage = "CFI must not exceed 500 characters")]
        public string? Cfi { get; set; }

        [Pattern("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color (e.g., #FF5733)")]
        public string? Color { get; set; }

        [Size(Max = 2000, ErrorMessage = "Notes must not exceed 2000 characters")]
        public string? Notes { get; set; }

        [Min(1, ErrorMessage = "Priority must be at least 1")]
        [Max(5, ErrorMessage = "Priority must not exceed 5")]
        public int Priority { get; set; }
    }
}
