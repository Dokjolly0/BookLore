using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboTestResponse
    {
        [JsonPropertyName("result")]
        public string? Result { get; set; }

        [JsonPropertyName("TestKey")]
        public string? TestKey { get; set; }

        [JsonPropertyName("Tests")]
        public Dictionary<string, object>? Tests { get; set; }
    }
}
