using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RuleField
    {
        [JsonPropertyName("library")]
        Library,

        [JsonPropertyName("title")]
        Title,

        [JsonPropertyName("subtitle")]
        Subtitle,

        [JsonPropertyName("authors")]
        Authors,

        [JsonPropertyName("categories")]
        Categories,

        [JsonPropertyName("publisher")]
        Publisher,

        [JsonPropertyName("publishedDate")]
        PublishedDate,

        [JsonPropertyName("seriesName")]
        SeriesName,

        [JsonPropertyName("seriesNumber")]
        SeriesNumber,

        [JsonPropertyName("seriesTotal")]
        SeriesTotal,

        [JsonPropertyName("pageCount")]
        PageCount,

        [JsonPropertyName("language")]
        Language,

        [JsonPropertyName("amazonRating")]
        AmazonRating,

        [JsonPropertyName("amazonReviewCount")]
        AmazonReviewCount,

        [JsonPropertyName("goodreadsRating")]
        GoodreadsRating,

        [JsonPropertyName("goodreadsReviewCount")]
        GoodreadsReviewCount,

        [JsonPropertyName("hardcoverRating")]
        HardcoverRating,

        [JsonPropertyName("hardcoverReviewCount")]
        HardcoverReviewCount,

        [JsonPropertyName("personalRating")]
        PersonalRating,

        [JsonPropertyName("fileType")]
        FileType,

        [JsonPropertyName("fileSize")]
        FileSize,

        [JsonPropertyName("readStatus")]
        ReadStatus,

        [JsonPropertyName("dateFinished")]
        DateFinished,

        [JsonPropertyName("lastReadTime")]
        LastReadTime,

        [JsonPropertyName("metadataScore")]
        MetadataScore,

        [JsonPropertyName("moods")]
        Moods,

        [JsonPropertyName("tags")]
        Tags
    }
}
