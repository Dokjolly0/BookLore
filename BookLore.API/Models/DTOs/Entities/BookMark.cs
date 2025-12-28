namespace BookLore.API.Models.DTOs.Entities
{
    public class BookMark
    {
        public long Id { get; set; }
        public required BookLoreUser User { get; set; }
        public long UserId { get; set; }
        public required Book Book { get; set; }
        public long BookId { get; set; }
        public required string Cfi { get; set; }
        public string? Title { get; set; }
        public string? Color { get; set; }
        public string? Notes { get; set; }
        public int Priority { get; set; }
        public required long Version { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required DateTime UpdatedAt { get; set; }
    }
}
