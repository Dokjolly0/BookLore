namespace BookLore.API.Models.DTOs.Generals
{
    public class BookMark
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long BookId { get; set; }
        public string? Cfi { get; set; }
        public string? Title { get; set; }
        public string? Color { get; set; }
        public string? Notes { get; set; }
        public int Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
