namespace BookLore.API.Models.DTOs.Generals
{
    public class KoboSyncSettings
    {
        public long Id  { get; set; }
        public string? UserId  { get; set; }
        public string? Token  { get; set; }
        public bool SyncEnabled  { get; set; }
        public float ProgressMarkAsReadingThreshold  { get; set; }
        public float ProgressMarkAsFinishedThreshold  { get; set; }
        public bool AutoAddToShelf  { get; set; }
        public string? HardcoverApiKey  { get; set; }
        public bool HardcoverSyncEnabled  { get; set; }
    }
}
