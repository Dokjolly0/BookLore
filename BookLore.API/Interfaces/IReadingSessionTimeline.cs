using BookLore.API.Enums;

namespace BookLore.API.Interfaces
{
    public interface IReadingSessionTimeline
    {
        long GetBookId();
        string GetBookTitle();
        BookFileType GetBookFileType();
        DateTime GetStartDate();
        DateTime GetEndDate();
        long GetTotalSessions();
        long GetTotalDurationSeconds();
    }
}
