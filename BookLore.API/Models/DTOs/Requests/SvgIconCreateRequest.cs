using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class SvgIconCreateRequest
    {
        [Required(ErrorMessage = "SVG name is required")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "SVG name must be between 1 and 255 characters")]
        [RegularExpression("^[a-zA-Z0-9-]+$", ErrorMessage = "SVG name can only contain alphanumeric characters and hyphens")]
        public required string SvgName { get; set; }

        [Required(ErrorMessage = "SVG data is required")]
        [StringLength(1_048_576, ErrorMessage = "SVG data must not exceed 1MB")]
        public required string SvgData { get; set; }
    }
}
