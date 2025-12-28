namespace BookLore.API.Models.DTOs.Requests
{
    public class UpdateUserSettingRequest
    {
        public required string Key { get; set; }
        public required object Value { get; set; }
    }
}
