namespace BookLore.API.Models.DTOs.Requests
{
    public class UserLoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}
