using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Requests
{
    public class BooksMetadataRefreshRequest
    {
        public HashSet<long> BookIds { get; set; } = [];
        public MetadataProvider MetadataProvider { get; set; }
        public bool ReplaceCover { get; set; }
    }
}
