namespace BookLore.API.Models.DTOs.Generals
{
    public class PdfViewerPreferences
    {
        public long BookId { get; set; }
        public string? Zoom { get; set; }
        public string? Spread { get; set; }
    }
}
