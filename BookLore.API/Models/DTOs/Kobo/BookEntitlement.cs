using BookLore.API.Enums;
using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class BookEntitlement
    {
        public required ActivePeriod ActivePeriod { get; set; }
        public required string Status { get; set; }
        public required AccessibilityEnum Accessibility { get; set; } = AccessibilityEnum.FullControl;
        public required string CrossRevisionId { get; set; }
        public required string RevisionId { get; set; }
        public required string Id { get; set; }
        public required string Created { get; set; }
        public required string LastModified { get; set; }

        [JsonPropertyName("IsRemoved")]
        public bool IsRemoved { get; set; }

        [JsonPropertyName("IsLocked")]
        public bool IsLocked { get; set; }

        public OriginCategory OriginCategory { get; set; } = OriginCategory.Imported;
    }

    public class ActivePeriod
    {
        public required string From { get; set; }
        public required string To { get; set; }
    }
}
