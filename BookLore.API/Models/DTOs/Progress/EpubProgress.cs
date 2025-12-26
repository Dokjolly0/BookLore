namespace BookLore.API.Models.DTOs.Progress
{
    public class EpubProgress
    {
        public required string Cfi { get; set; }
        public float Percentage { get; set; }
    }
}
