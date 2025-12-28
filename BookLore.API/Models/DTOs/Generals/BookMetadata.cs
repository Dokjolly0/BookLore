using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class BookMetadata
    {
        public long BookId { get; set; }
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? Publisher { get; set; }
        public DateTimeOffset PublishedDate { get; set; }
        public string? Description { get; set; }
        public string? SeriesName { get; set; }
        public float SeriesNumber { get; set; }
        public int SeriesTotal { get; set; }
        public string? Isbn13 { get; set; }
        public string? Isbn10 { get; set; }
        public int PageCount { get; set; }
        public LanguageEnum Language { get; set; }
        public string? Asin { get; set; }
        public double AmazonRating { get; set; }
        public int AmazonReviewCount { get; set; }
        public string? GoodreadsId { get; set; }
        public string? ComicvineId { get; set; }
        public double GoodreadsRating { get; set; }
        public int GoodreadsReviewCount { get; set; }
        public string? HardcoverId { get; set; }
        public int HardcoverBookId { get; set; }
        public double HardcoverRating { get; set; }
        public int HardcoverReviewCount { get; set; }
        public string? DoubanId { get; set; }
        public double DoubanRating { get; set; }
        public int DoubanReviewCount { get; set; }
        public string? GoogleId { get; set; }
        public DateTimeOffset CoverUpdatedOn { get; set; }
        public HashSet<string?>? Authors { get; set; }
        public HashSet<string?>? Categories { get; set; }
        public HashSet<string?>? Moods { get; set; }
        public HashSet<string?>? Tags { get; set; }
        public MetadataProvider Provider { get; set; }
        public string? ThumbnailUrl { get; set; }
        public List<BookReview>? BookReviews { get; set; }
        public bool TitleLocked { get; set; }
        public bool SubtitleLocked { get; set; }
        public bool PublisherLocked { get; set; }
        public bool PublishedDateLocked { get; set; }
        public bool DescriptionLocked { get; set; }
        public bool SeriesNameLocked { get; set; }
        public bool SeriesNumberLocked { get; set; }
        public bool SeriesTotalLocked { get; set; }
        public bool Isbn13Locked { get; set; }
        public bool Isbn10Locked { get; set; }
        public bool AsinLocked { get; set; }
        public bool GoodreadsIdLocked { get; set; }
        public bool ComicvineIdLocked { get; set; }
        public bool HardcoverIdLocked { get; set; }
        public bool HardcoverBookIdLocked { get; set; }
        public bool DoubanIdLocked { get; set; }
        public bool GoogleIdLocked { get; set; }
        public bool PageCountLocked { get; set; }
        public bool LanguageLocked { get; set; }
        public bool AmazonRatingLocked { get; set; }
        public bool AmazonReviewCountLocked { get; set; }
        public bool GoodreadsRatingLocked { get; set; }
        public bool GoodreadsReviewCountLocked { get; set; }
        public bool HardcoverRatingLocked { get; set; }
        public bool HardcoverReviewCountLocked { get; set; }
        public bool DoubanRatingLocked { get; set; }
        public bool DoubanReviewCountLocked { get; set; }
        public bool CoverLocked { get; set; }
        public bool AuthorsLocked { get; set; }
        public bool CategoriesLocked { get; set; }
        public bool MoodsLocked { get; set; }
        public bool TagsLocked { get; set; }
        public bool ReviewsLocked { get; set; }
    }
}
