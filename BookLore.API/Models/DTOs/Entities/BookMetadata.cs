using BookLore.API.Enums;
using System.Collections.Generic;

namespace BookLore.API.Models.DTOs.Entities
{
    public class BookMetadata
    {
        public long BookId { get; set; }
        public required string Title { get; set; }
        public string? Subtitle { get; set; }
        public string? Publisher { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Description { get; set; }
        public string? SeriesName { get; set; }
        public float SeriesNumber { get; set; }
        public int SeriesTotal { get; set; }
        public string? Isbn10 { get; set; }
        public string? Isbn13 { get; set; }
        public int PageCount { get; set; }
        public LanguageEnum Language { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public DateTimeOffset CoverUpdatedOn { get; set; }
        public double AmazonRating { get; set; }
        public int AmazonReviewCount { get; set; }
        public double GoodreadsRating { get; set; }
        public int GoodreadsReviewCount { get; set; }
        public double HardcoverRating { get; set; }
        public int HardcoverReviewCount { get; set; }
        public string? Asin { get; set; }
        public string? GoodreadsId { get; set; }
        public string? HardcoverId { get; set; }
        public int HardcoverBookId { get; set; }
        public string? GoogleId { get; set; }
        public string? ComicvineId { get; set; }
        public bool TitleLocked { get; set; }
        public bool SubtitleLocked { get; set; }
        public bool PublisherLocked { get; set; }
        public bool PublishedDateLocked { get; set; }
        public bool DescriptionLocked { get; set; }
        public bool Isbn10Locked { get; set; }
        public bool Isbn13Locked { get; set; }
        public bool AsinLocked { get; set; }
        public bool PageCountLocked { get; set; }
        public bool LanguageLocked { get; set; }
        public bool AmazonRatingLocked { get; set; }
        public bool AmazonReviewCountLocked { get; set; }
        public bool GoodreadsRatingLocked { get; set; }
        public bool GoodreadsReviewCountLocked { get; set; }
        public bool HardcoverRatingLocked { get; set; }
        public bool HardcoverReviewCountLocked { get; set; }
        public bool CoverLocked { get; set; }
        public bool SeriesNameLocked { get; set; }
        public bool SeriesNumberLocked { get; set; }
        public bool SeriesTotalLocked { get; set; }
        public bool AuthorsLocked { get; set; }
        public bool CategoriesLocked { get; set; }
        public bool MoodsLocked { get; set; }
        public bool TagsLocked { get; set; }
        public bool GoodreadsIdLocked { get; set; }
        public bool HardcoverIdLocked { get; set; }
        public bool HardcoverBookIdLocked { get; set; }
        public bool GoogleIdLocked { get; set; }
        public bool ComicvineIdLocked { get; set; }
        public bool ReviewsLocked { get; set; }
        public string? EmbeddingVector { get; set; }
        public DateTimeOffset EmbeddingUpdatedAt { get; set; }
        public string? SearchText { get; set; }
        public void updateSearchText()
        {
            this.SearchText = BookUtils.buildSearchText(this);
        }
        public Book? Book { get; set; }
        public HashSet<Author>? Authors { get; set; }
        public HashSet<Category>? Categories;
        public HashSet<Mood>? Moods { get; set; }
        public HashSet<Tag>? Tags { get; set; }
        public HashSet<BookReview> reviews = [];

        public void applyLockToAllFields(bool _lock)
        {
            this.TitleLocked = _lock;
            this.SubtitleLocked = _lock;
            this.PublisherLocked = _lock;
            this.PublishedDateLocked = _lock;
            this.DescriptionLocked = _lock;
            this.Isbn10Locked = _lock;
            this.Isbn13Locked = _lock;
            this.AsinLocked = _lock;
            this.PageCountLocked = _lock;
            this.LanguageLocked = _lock;
            this.CoverLocked = _lock;
            this.SeriesNameLocked = _lock;
            this.SeriesNumberLocked = _lock;
            this.SeriesTotalLocked = _lock;
            this.AuthorsLocked = _lock;
            this.CategoriesLocked = _lock;
            this.MoodsLocked = _lock;
            this.TagsLocked = _lock;
            this.AmazonRatingLocked = _lock;
            this.AmazonReviewCountLocked = _lock;
            this.GoodreadsRatingLocked = _lock;
            this.GoodreadsReviewCountLocked = _lock;
            this.HardcoverRatingLocked = _lock;
            this.HardcoverReviewCountLocked = _lock;
            this.ComicvineIdLocked = _lock;
            this.GoodreadsIdLocked = _lock;
            this.HardcoverIdLocked = _lock;
            this.HardcoverBookIdLocked = _lock;
            this.GoogleIdLocked = _lock;
            this.ReviewsLocked = _lock;
        }

        public bool AreAllFieldsLocked()
        {
            return (
                this.TitleLocked &&
                this.SubtitleLocked &&
                this.PublisherLocked &&
                this.PublishedDateLocked &&
                this.DescriptionLocked &&
                this.Isbn10Locked &&
                this.Isbn13Locked &&
                this.AsinLocked &&
                this.PageCountLocked &&
                this.LanguageLocked &&
                this.CoverLocked &&
                this.SeriesNameLocked &&
                this.SeriesNumberLocked &&
                this.SeriesTotalLocked &&
                this.AuthorsLocked &&
                this.CategoriesLocked &&
                this.MoodsLocked &&
                this.TagsLocked &&
                this.AmazonRatingLocked &&
                this.AmazonReviewCountLocked &&
                this.GoodreadsRatingLocked &&
                this.GoodreadsReviewCountLocked &&
                this.HardcoverRatingLocked &&
                this.HardcoverReviewCountLocked &&
                this.GoodreadsIdLocked &&
                this.ComicvineIdLocked &&
                this.HardcoverIdLocked &&
                this.HardcoverBookIdLocked &&
                this.GoogleIdLocked &&
                this.ReviewsLocked
            );
        }
    }
}
