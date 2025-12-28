using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class SvgIconBatchRequest
    {
        [Required(ErrorMessage = "Icons list cannot be empty")]
        [MinLength(1, ErrorMessage = "Icons list cannot be empty")]
        public required List<SvgIconCreateRequest> Icons { get; set; }
    }
}
