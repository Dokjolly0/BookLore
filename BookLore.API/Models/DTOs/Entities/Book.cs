using BookLore.API.Enums;
using BookLore.API.Models.DTOs.Generals;

namespace BookLore.API.Models.DTOs.Entities
{
    public class Book
    {
        public long Id { get; set; }
        public string? FileName { get; set; }
        public string? FileSubPath { get; set; }
        public BookFileType BookType { get; set; }
        public long FileSizeKb { get; set; }
        public float MetadataMatchScore { get; set; }
        public BookMetadataEntity? Metadata { get; set; }
        public required LibraryEntity Library { get; set; }
        public required LibraryPathEntity LibraryPath { get; set; }
        public DateTimeOffset AddedOn { get; set; }
        public string? InitialHash { get; set; }
        public string? CurrentHash { get; set; }
        public bool Deleted { get; set; }
        public DateTimeOffset DeletedAt { get; set; }
        public virtual ICollection<ShelfEntity>? Shelves { get; set; }
        public HashSet<BookRecommendationLite>? SimilarBooksJson { get; set; }
        public virtual ICollection<BookAdditionalFile>? AdditionalFiles { get; set; }
        public virtual ICollection<UserBookProgressEntity>? UserBookProgress { get; set; }

        public string GetFullFilePath()
        {
            if (LibraryPath?.Path == null || string.IsNullOrEmpty(FileSubPath) || string.IsNullOrEmpty(FileName))
            {
                throw new InvalidOperationException(
                    "Cannot construct file path: missing library path, file subpath, or file name"
                );
            }

            return Path.Combine(LibraryPath.Path, FileSubPath, FileName);
        }
    }
}
