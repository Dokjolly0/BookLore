namespace BookLore.API.Models.DTOs.Entities
{
    public class BookMetadataAuthorMapping
    {
        public long BookId { get; set; }
        public long AuthorId { get; set; }
        public BookMetadata? Book { get; set; }
        public Author? Author { get; set; }
    }
}
