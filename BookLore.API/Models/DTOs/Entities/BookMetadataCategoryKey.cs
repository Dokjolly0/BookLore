namespace BookLore.API.Models.DTOs.Entities
{
    public record BookMetadataCategoryKey
    {
        public long BookId { get; set; }
        public long CategoryId { get; set; }
    }
}
