namespace BookLore.API.Interfaces
{
    public interface IFavoriteReadingDay
    {
        int GetDayOfWeek();
        long GetSessionCount();
        long GetTotalDurationSeconds();
    }
}
