namespace BookLore.API.Models.DTOs.Requests
{
    public class OpdsUserV2CreateRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required OpdsSortOrder SortOrder { get; set; }
    }
}
