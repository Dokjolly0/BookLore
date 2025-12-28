using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Generals
{
    public class OpdsUser
    {
        public long Id { get; set; }
        public string? Username { get; set; }

        [JsonIgnore]
        public string? Password { get; set; }
    }
}
