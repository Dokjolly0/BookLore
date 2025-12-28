namespace BookLore.API.Models.DTOs.Requests
{
    public class ChangeUserPasswordRequest
    {
        public required long UserId { get; set; }
        public required string NewPassword { get; set; } 
    }
}
