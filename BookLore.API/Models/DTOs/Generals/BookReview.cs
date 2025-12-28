using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class BookReview
    {
        public long Id { get; set; }
        public MetadataProvider MetadataProvider { get; set; }
        public string? ReviewerName { get; set; }
        public string? Title { get; set; }
        public float Rating { get; set; }
        public DateTimeOffset Date { get; set; }
        public string? Body { get; set; }
        public string? country { get; set; }
        public bool Spoiler { get; set; }
        public int FollowersCount { get; set; }
        public int TextReviewsCount { get; set; }
    }
}
