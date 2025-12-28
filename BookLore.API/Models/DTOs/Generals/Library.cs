using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class Library
    {
        public required long Id  { get; set; }
        public required string Name  { get; set; }
        public required Sort Sort  { get; set; }
        public required string Icon  { get; set; }
        public required IconType IconType  { get; set; }
        public required string FileNamingPattern  { get; set; }
        public required bool Watch  { get; set; }
        public required List<LibraryPath> Paths  { get; set; }
        public required LibraryScanMode ScanMode  { get; set; }
        public required BookFileType DefaultBookFormat  { get; set; }
    }
}
