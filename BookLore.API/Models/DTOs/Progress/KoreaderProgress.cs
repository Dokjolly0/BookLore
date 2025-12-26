namespace BookLore.API.Models.DTOs.Progress
{
    public class KoreaderProgress
    {
        public long Timestamp { get; set; }
        public string Document { get; set; } = string.Empty;
        public float Percentage { get; set; }
        public string Progress { get; set; } = string.Empty;
        public string Device { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
    }
}
