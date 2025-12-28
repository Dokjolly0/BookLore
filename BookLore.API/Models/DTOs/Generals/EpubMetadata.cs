using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class EpubMetadata
    {
        public long BookId  { get; set; }
        public string? Title  { get; set; }
        public string? Subtitle  { get; set; }
        public string? Publisher  { get; set; }
        public DateTime PublishedDate  { get; set; }
        public string? Description  { get; set; }
        public string? SeriesName  { get; set; }
        public float SeriesNumber  { get; set; }
        public int SeriesTotal  { get; set; }
        public string? Isbn13  { get; set; }
        public string? Isbn10  { get; set; }
        public int PageCount  { get; set; }
        public LanguageEnum Language  { get; set; }
        public string? Asin  { get; set; }
        public double AmazonRating  { get; set; }
        public int AmazonReviewCount  { get; set; }
        public string? GoodreadsId  { get; set; }
        public string? ComicvineId  { get; set; }
        public double GoodreadsRating  { get; set; }
        public int GoodreadsReviewCount  { get; set; }
        public string? HardcoverId  { get; set; }
        public double HardcoverRating  { get; set; }
        public int HardcoverReviewCount  { get; set; }
        public string? GoogleId  { get; set; }
        public HashSet<string>? Aauthors  { get; set; }
        public HashSet<string>? Categories  { get; set; }
    }
}
