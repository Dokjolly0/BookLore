using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class AdditionalFile
    {
        public required long Id { get; set; }
        public required long BookId { get; set; }
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public required string FileSubPath { get; set; }
        public required AdditionalFileType AdditionalFileType { get; set; }
        public required long FileSizeKb { get; set; }
        public required string Description { get; set; }
        public required DateTimeOffset AddedOn { get; set; }
    }
}
