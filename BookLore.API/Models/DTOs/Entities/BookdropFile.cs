namespace BookLore.API.Models.DTOs.Entities
{
    public class BookdropFile
    {
        public long Id { get; set; }
        public required string FilePath { get; set; }
        public required string FileName { get; set; }
        public long FileSize { get; set; }
        public required Status Status { get; set; }
        public string? OriginalMetadata { get; set; }
        public string? FetchedMetadata { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public enum Status
    {
        PendingReview = 0,
        Finalized = 1,
    }
}
