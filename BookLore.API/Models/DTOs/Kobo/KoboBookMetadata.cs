using BookLore.API.Enums;
using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboBookMetadata
    {
        public required string CrossRevisionId { get; set; }
        public required string RevisionId { get; set; }
        public Publisher? Publisher { get; set; }
        public required string PublicationDate { get; set; }

        public LanguageEnum Language { get; set; } = LanguageEnum.Italian;

        public required string Isbn { get; set; }
        public required string Genre { get; set; }
        public required string Slug { get; set; }
        public required string CoverImageId { get; set; }

        [JsonPropertyName("IsSocialEnabled")]
        public bool IsSocialEnabled { get; set; } = false;

        public required string WorkId { get; set; }

        public List<object> ExternalIds { get; set; } = new();

        [JsonPropertyName("IsPreOrder")]
        public bool IsPreOrder { get; set; } = false;

        public List<ContributorRole> ContributorRoles { get; set; } = new();

        [JsonPropertyName("IsInternetArchive")]
        public bool IsInternetArchive { get; set; } = false;

        public required string EntitlementId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }

        public List<string> Categories { get; set; } = ["00000000-0000-0000-0000-000000000001"];

        public List<DownloadUrl> DownloadUrls { get; set; } = new();

        public List<string> Contributors { get; set; } = new();

        public Series? Series { get; set; }

        public CurrentDisplayPrice CurrentDisplayPrice { get; set; } = new() { TotalAmount = 0, CurrencyCode = "USD" };

        public CurrentLoveDisplayPrice CurrentLoveDisplayPrice { get; set; } = new() { TotalAmount = 0 };

        [JsonPropertyName("IsEligibleForKoboLove")]
        public bool IsEligibleForKoboLove { get; set; } = false;

        public Dictionary<string, string> PhoneticPronunciations { get; set; } = new();
    }

    public class Publisher
    {
        public required string Name { get; set; }
        public required string Imprint { get; set; }
    }

    public class ContributorRole
    {
        public required string Name { get; set; }
    }

    public class DownloadUrl
    {
        public string DrmType { get; set; } = "None";
        public required string Format { get; set; }
        public required string Url { get; set; }
        public long Size { get; set; }
        public string Platform { get; set; } = "Generic";
    }

    public class Series
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Number { get; set; }
        public double NumberFloat { get; set; }
    }

    public class CurrentDisplayPrice
    {
        public double TotalAmount { get; set; }
        public required string CurrencyCode { get; set; }
    }

    public class CurrentLoveDisplayPrice
    {
        public double TotalAmount { get; set; }
    }
}
