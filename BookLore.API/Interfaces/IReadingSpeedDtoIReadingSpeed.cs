namespace BookLore.API.Interfaces
{
    public interface IReadingSpeedDtoIReadingSpeed
    {
        int GetTotalSessions();
        double GetAvgProgressPerMinute();
        DateTime GetDate();
    }
}
