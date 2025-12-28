namespace BookLore.API.Models.DTOs.Entities
{
    public class AppMigration
    {
        public required string Key { get; set; }
        public required DateTime ExecutedAt { get; set; }
        public string? Description { get; set; }
    }
}
