namespace BookLore.API.Models.DTOs.Requests
{
    public class TaskCronConfigRequest
    {
        public required string CronExpression { get; set; }
        public required bool Enabled { get; set; }
    }
}
