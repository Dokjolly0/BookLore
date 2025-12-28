namespace BookLore.API.Models.DTOs.Generals
{
    public class BookWithNeighbors
    {
        public Book? CurrentBook { get; set; }
        public long PreviousBookId { get; set; }
        public long NextBookId { get; set; }
    }
}
