using BookLore.API.Models.DTOs.Generals;

namespace BookLore.API.Models.DTOs.Entities
{
    public record BookMetadataAuthorKey
    {
        public long BookId { get; set; }
        public long AuthorId { get; set; }
    }
}
