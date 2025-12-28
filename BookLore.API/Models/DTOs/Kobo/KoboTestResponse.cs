using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboTestResponse
    {
        [JsonPropertyName("result")]
        public string? Result { get; set; }

        [JsonPropertyName("testKey")]
        public string? TestKey { get; set; }

        [JsonPropertyName("tests")]
        public Dictionary<string, object>? Tests { get; set; }
    }
}
