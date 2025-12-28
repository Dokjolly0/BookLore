namespace BookLore.API.Models.DTOs.Generals
{
    public class BookdropFile
    {
        public long Id { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
        public BookMetadata? OriginalMetadata { get; set; }
        public BookMetadata? FetchedMetadata { get; set; }
        public string? CreatedAt { get; set; }
        public string? UpdatedAt { get; set; }
        public Status Status { get; set; }
    }
}
