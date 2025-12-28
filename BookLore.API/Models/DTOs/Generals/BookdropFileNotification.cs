namespace BookLore.API.Models.DTOs.Generals
{
    public class BookdropFileNotification
    {
        public int PendingCount { get; set; }
        public int TotalCount { get; set; }
        public string? LastUpdatedAt { get; set; }
    }
}
