using BookLore.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class MetadataRefreshOptions
    {
        public long LibraryId { get; set; }
        public bool RefreshCovers { get; set; }
        public bool MergeCategories { get; set; }
        public bool ReviewBeforeApply { get; set; }

        [Required(ErrorMessage = "Field options cannot be null")]
        public required FieldOptions FieldOptions { get; set; }

        [Required(ErrorMessage = "Enabled fields cannot be null")]
        public required EnabledFields EnabledFields { get; set; }
    }

    public class FieldOptions
    {
        public FieldProvider? Title { get; set; }
        public FieldProvider? Subtitle { get; set; }
        public FieldProvider? Description { get; set; }
        public FieldProvider? Authors { get; set; }
        public FieldProvider? Publisher { get; set; }
        public FieldProvider? PublishedDate { get; set; }
        public FieldProvider? SeriesName { get; set; }
        public FieldProvider? SeriesNumber { get; set; }
        public FieldProvider? SeriesTotal { get; set; }
        public FieldProvider? Isbn13 { get; set; }
        public FieldProvider? Isbn10 { get; set; }
        public FieldProvider? Language { get; set; }
        public FieldProvider? Categories { get; set; }
        public FieldProvider? Cover { get; set; }
        public FieldProvider? PageCount { get; set; }
        public FieldProvider? Asin { get; set; }
        public FieldProvider? GoodreadsId { get; set; }
        public FieldProvider? ComicvineId { get; set; }
        public FieldProvider? HardcoverId { get; set; }
        public FieldProvider? GoogleId { get; set; }
        public FieldProvider? AmazonRating { get; set; }
        public FieldProvider? AmazonReviewCount { get; set; }
        public FieldProvider? GoodreadsRating { get; set; }
        public FieldProvider? GoodreadsReviewCount { get; set; }
        public FieldProvider? HardcoverRating { get; set; }
        public FieldProvider? HardcoverReviewCount { get; set; }
        public FieldProvider? Moods { get; set; }
        public FieldProvider? Tags { get; set; }
    }

    public class FieldProvider
    {
        public MetadataProvider P1 { get; set; }
        public MetadataProvider P2 { get; set; }
        public MetadataProvider P3 { get; set; }
        public MetadataProvider P4 { get; set; }
    }

    public class EnabledFields
    {
        public bool Title { get; set; }
        public bool Subtitle { get; set; }
        public bool Description { get; set; }
        public bool Authors { get; set; }
        public bool Publisher { get; set; }
        public bool PublishedDate { get; set; }
        public bool SeriesName { get; set; }
        public bool SeriesNumber { get; set; }
        public bool SeriesTotal { get; set; }
        public bool Isbn13 { get; set; }
        public bool Isbn10 { get; set; }
        public bool Language { get; set; }
        public bool Categories { get; set; }
        public bool Cover { get; set; }
        public bool PageCount { get; set; }
        public bool Asin { get; set; }
        public bool GoodreadsId { get; set; }
        public bool ComicvineId { get; set; }
        public bool HardcoverId { get; set; }
        public bool GoogleId { get; set; }
        public bool AmazonRating { get; set; }
        public bool AmazonReviewCount { get; set; }
        public bool GoodreadsRating { get; set; }
        public bool GoodreadsReviewCount { get; set; }
        public bool HardcoverRating { get; set; }
        public bool HardcoverReviewCount { get; set; }
        public bool Moods { get; set; }
        public bool Tags { get; set; }
    }
}
