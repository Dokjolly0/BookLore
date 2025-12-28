using BookLore.API.Enums;
using System.Runtime.InteropServices;

namespace BookLore.API.Models.DTOs.Requests
{
    public class FetchMetadataRequest
    {
        public long BookId { get; set; }
        public required List<MetadataProvider> Providers { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Asin { get; set; } = string.Empty;
    }
}
