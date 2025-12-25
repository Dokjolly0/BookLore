using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboAuthentication
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public TokenType TokenType { get; set; } = TokenType.Bearer;
        public required string TrackingId { get; set; }
        public required string UserKey { get; set; }
    }
}
