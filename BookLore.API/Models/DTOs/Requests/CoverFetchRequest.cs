namespace BookLore.API.Models.DTOs.Requests
{
    public class CoverFetchRequest
    {
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
    }
}
