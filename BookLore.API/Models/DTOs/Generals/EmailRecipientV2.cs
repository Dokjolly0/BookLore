namespace BookLore.API.Models.DTOs.Generals
{
    public class EmailRecipientV2
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public bool DefaultRecipient { get; set; }
    }
}
