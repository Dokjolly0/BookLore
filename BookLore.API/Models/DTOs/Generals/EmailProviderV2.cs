namespace BookLore.API.Models.DTOs.Generals
{
    public class EmailProviderV2
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Name { get; set; }
        public string? Host { get; set; }
        public int Port { get; set; }
        public string? Username { get; set; }
        public string? FromAddress { get; set; }
        public bool Auth { get; set; }
        public bool StartTls { get; set; }
        public bool DefaultProvider { get; set; }
        public bool Shared { get; set; }
    }
}
