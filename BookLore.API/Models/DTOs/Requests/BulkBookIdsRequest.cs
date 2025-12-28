using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class BulkBookIdsRequest
    {
        [Required(ErrorMessage = "At least one book ID is required")]
        [MinLength(1, ErrorMessage = "At least one book ID is required")]
        public required HashSet<long> BookIds { get; set; }
    }
}
