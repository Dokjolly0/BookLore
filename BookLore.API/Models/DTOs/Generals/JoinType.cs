using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Generals
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JoinType
    {
        [JsonPropertyName("and")]
        And,

        [JsonPropertyName("or")]
        Or
    }
}
