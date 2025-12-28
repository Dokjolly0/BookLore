namespace BookLore.API.Models.DTOs.Generals
{
    public class LibraryPath
    {
        public required long Id  { get; set; }
        public required long LibraryId  { get; set; }
        public required string Path  { get; set; }
    }
}
