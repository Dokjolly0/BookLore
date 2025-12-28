namespace BookLore.API.Interfaces
{
    public interface IPeakReadingHour
    {
        int GetHourOfDay();
        long GetSessionCount();
        long GetTotalDurationSeconds();
    }
}
