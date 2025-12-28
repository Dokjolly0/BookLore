namespace BookLore.API.Models.DTOs.Entities
{
    public record Author
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public ICollection<BookMetadataEntity>? BookMetadataEntityList { get; set; }
    }
}
