namespace BookLore.API.Models.DTOs.Entities
{
    public class AppSetting
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public required string Value { get; set; }
    }
}
