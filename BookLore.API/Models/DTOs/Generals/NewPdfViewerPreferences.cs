using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class NewPdfViewerPreferences
    {
        public long BookId { get; set; }
        public NewPdfPageSpread PageSpread { get; set; }
        public NewPdfPageViewMode PageViewMode { get; set; }
    }
}
