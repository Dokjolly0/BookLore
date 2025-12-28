namespace BookLore.API.Models.DTOs.Requests
{
    public class BookdropFinalizeRequest
    {
        public bool SelectAll { get; set; }
        public List<long> ExcludeIds { get; set; } = [];
        public required List<BookdropFinalizeFile> Files { get; set; }
        public long DefaultLibraryId { get; set; }
        public long DefaultPathId { get; set; }
    }

    public class BookdropFinalizeFile
    {
        public long FileId { get; set; }
        public long LibraryId { get; set; }
        public long PathId { get; set; }
        public BookMetadata Metadata { get; set; }
    }
}
