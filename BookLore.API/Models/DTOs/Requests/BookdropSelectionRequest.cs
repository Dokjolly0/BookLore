namespace BookLore.API.Models.DTOs.Requests
{
    public class BookdropSelectionRequest
    {
        public bool SelectAll { get; set; }
        public List<long> ExcludedIds { get; set; } = [];
        public List<long> SelectedIds { get; set; } = [];
    }
}
