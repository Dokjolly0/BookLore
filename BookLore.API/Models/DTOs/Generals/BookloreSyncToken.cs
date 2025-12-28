namespace BookLore.API.Models.DTOs.Generals
{
    public class BookloreSyncToken
    {
        public string? OngoingSyncPointId { get; set; }
        public string? LastSuccessfulSyncPointId { get; set; }
        public string? RawKoboSyncToken { get; set; }
    }
}
