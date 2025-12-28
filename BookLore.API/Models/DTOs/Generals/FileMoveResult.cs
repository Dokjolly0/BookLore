namespace BookLore.API.Models.DTOs.Generals
{
    public class FileMoveResult
    {
        public bool Moved  { get; set; }
        public string? NewFileName  { get; set; }
        public string? NewFileSubPath  { get; set; }
    }
}
