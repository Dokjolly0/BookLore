using BookLore.API.Enums;
using BookLore.API.Models.DTOs.Progress;

namespace BookLore.API.Models.DTOs.Generals
{
    public class Book
    {
        public required long Id { get; set; }
        public required BookFileType BookType { get; set; }
        public required long LibraryId { get; set; }
        public required string LibraryName { get; set; }
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public required string FileSubPath { get; set; }
        public required long FileSizeKb { get; set; }
        public required string Title { get; set; }
        public required DateTimeOffset LastReadTime { get; set; }
        public required DateTimeOffset AddedOn { get; set; }
        public required BookMetadata Metadata { get; set; }
        public required float MetadataMatchScore { get; set; }
        public required PdfProgress PdfProgress { get; set; }
        public required EpubProgress EpubProgress { get; set; }
        public required CbxProgress CbxProgress { get; set; }
        public required KoProgress KoreaderProgress { get; set; }
        public required KoboProgress KoboProgress { get; set; }
        public required int PersonalRating { get; set; }
        public required HashSet<Shelf> Shelves { get; set; }
        public required string ReadStatus { get; set; }
        public required DateTimeOffset DateFinished { get; set; }
        public required LibraryPath LibraryPath { get; set; }
        public required List<AdditionalFile> AlternativeFormats { get; set; }
        public required List<AdditionalFile> SupplementaryFiles { get; set; }
    }
}
