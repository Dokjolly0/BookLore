namespace BookLore.API.Models.DTOs.Kobo
{
    public class BookEntitlementContainer
    {
        public required BookEntitlement BookEntitlement {  get; set; }
        public required KoboBookMetadata BookMetadata { get; set; }
        public required KoboReadingState ReadingState { get; set; }
    }
}
