namespace BookLore.API.Models.DTOs.Requests
{
    public class CreateEmailProviderRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public bool Auth { get; set; }
        public bool StartTls { get; set; }
        public bool Shared { get; set; }
    }
}
