namespace BookLore.API.Models.DTOs.Progress
{
    public class ToggleFieldLocksRequest
    {
        public required List<string> BookIds { get; set; }
        public required Dictionary<string, string> FieldActions { get; set; }
    }
}
