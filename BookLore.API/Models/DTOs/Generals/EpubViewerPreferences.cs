namespace BookLore.API.Models.DTOs.Generals
{
    public class EpubViewerPreferences
    {
        public long BookId  { get; set; }
        public string Theme  { get; set; }
        public string Font  { get; set; }
        public string Flow  { get; set; }
        public string Spread  { get; set; }
        public int FontSize  { get; set; }
        public float LetterSpacing  { get; set; }
        public float LineHeight  { get; set; }
    }
}
