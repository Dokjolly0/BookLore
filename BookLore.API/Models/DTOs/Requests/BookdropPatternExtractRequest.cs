namespace BookLore.API.Models.DTOs.Requests
{
    public class BookdropPatternExtractRequest
    {
        public string Pattern { get; set; } = string.Empty;
        public bool SelectAll { get; set; }
        public List<long> ExcludedIds { get; set; } = [];
        public List<long> SelectedIds { get; set; } = [];
        public bool Preview { get; set; }
    }
}
