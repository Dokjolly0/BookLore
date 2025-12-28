namespace BookLore.API.Models.DTOs.Entities
{
    public class BookMetadataCategoryMapping
    {
        public long BookId { get; set; }
        public long CategoryId { get; set; }
        public BookMetadata Book { get; set; }
        public Category Category { get; set; }
    }
}
