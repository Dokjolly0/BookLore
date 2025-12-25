using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboReadingState
    {
        public required string EntitlementId { get; set; }
        public required string Created { get; set; }
        public required string LastModified { get; set; }
        public required StatusInfo StatusInfo { get; set; }
        public required Statistics Statistics { get; set; }
        public required CurrentBookmark CurrentBookmark { get; set; }
        public required string PriorityTimestamp { get; set; }
    }

    public class StatusInfo
    {
        public required string LastModified { get; set; }
        public required KoboReadStatus Status { get; set; }
        public required int TimesStartedReading { get; set; }
        public required string LastTimeStartedReading { get; set; }
        public required string LastTimeFinished {  get; set; }
    }

    public class Statistics
    {
        public required string LastModified;
        public required int SpentReadingMinutes;
        public required int RemainingTimeMinutes;
    }

    public class CurrentBookmark
    {
        public required string LastModified;
        public required int ProgressPercent;
        public required int ContentSourceProgressPercent;
        public required Location Location;
    }

    public class Location
    {
        public required string Value { get; set; }
        public required string Type { get; set; }
        public required string Source { get; set; }
    }
}
