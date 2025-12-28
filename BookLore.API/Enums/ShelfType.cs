using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ShelfType
    {
        Kobo = 0
    }
}
