using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class MetadataRefreshRequest
    {
        [Required(ErrorMessage = "Refresh type cannot be null")]
        public required RefreshType RefreshType { get; set; }

        public required long LibraryId { get; set; }
        public required HashSet<long> BookIds { get; set; }
        public required MetadataRefreshOptions RefreshOptions { get; set; }
    }
}
