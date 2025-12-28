using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class CbxViewerPreferences
    {
        public long BookId { get; set; }
        public CbxPageSpread PageSpread { get; set; }
        public CbxPageViewMode PageViewMode { get; set; }
        public CbxPageFitMode FitMode { get; set; }
        public CbxPageScrollMode ScrollMode { get; set; }
        public CbxBackgroundColor BackgroundColor { get; set; }
    }
}
