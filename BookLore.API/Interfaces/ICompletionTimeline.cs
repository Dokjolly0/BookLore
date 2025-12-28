using BookLore.API.Enums;

namespace BookLore.API.Interfaces
{
    public interface ICompletionTimeline
    {
        int GetYear();
        int GetMonth();
        ReadStatus GetReadStatus();
        long GetBookCount();
    }
}
