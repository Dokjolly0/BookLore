using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Entities
{
    public class BookAdditionalFile
    {
        public long Id { get; set; }
        public required Book Book { get; set; }
        public required string FileName { get; set; }
        public required string FileSubPath { get; set; }
        public required AdditionalFileType AdditionalFileType { get; set; }
        public long? FileSizeKb { get; set; }
        public string? InitialHash { get; set; }
        public string? CurrentHash { get; set; }
        public string? AltFormatCurrentHash { get; set; }
        public string? Description { get; set; }
        public DateTime? AddedOn { get; set; }

        public string GetFullFilePath()
        {
            if (Book?.LibraryPath?.Path == null || string.IsNullOrEmpty(FileSubPath) || string.IsNullOrEmpty(FileName))
            {
                throw new InvalidOperationException("Cannot construct file path: missing book, library path, file subpath, or file name");
            }

            return Path.Combine(Book.LibraryPath.Path, FileSubPath, FileName);
        }
    }
}
