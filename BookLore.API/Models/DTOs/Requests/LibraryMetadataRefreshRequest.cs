using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Requests
{
    public class LibraryMetadataRefreshRequest
    {
        public long LibraryId { get; set; }
        public MetadataProvider MetadataProvider { get; set; }
        public bool ReplaceCover { get; set; }
    }
}
