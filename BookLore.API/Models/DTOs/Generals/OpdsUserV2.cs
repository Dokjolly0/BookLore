using BookLore.API.Enums;
using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Generals
{
    public class OpdsUserV2
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Username { get; set; }

        [JsonIgnore]
        public string? PasswordHash { get; set; }
        public OpdsSortOrder SortOrder { get; set; }
    }
}
