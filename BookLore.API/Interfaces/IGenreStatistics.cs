namespace BookLore.API.Interfaces
{
    public interface IGenreStatistics
    {
        string GetGenre();
        long GetBookCount();
        long GetTotalSessions();
        long GetTotalDurationSeconds();
    }
}
