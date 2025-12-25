using BookLore.API.Models.Interfaces;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class ChangedReadingState : IEntitlement
    {
        public required WrappedReadingState ChangeReadingState { get; set; }
    }

    public class WrappedReadingState
    {
        public required KoboReadingState ReadingState { get; set; }
    }
}
