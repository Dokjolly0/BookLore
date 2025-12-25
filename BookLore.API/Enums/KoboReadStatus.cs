using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    public enum KoboReadStatus
    {
        [JsonPropertyName("ReadyToRead")]
        READY_TO_READ = 0,

        [JsonPropertyName("Finished")]
        FINISHED = 1,

        [JsonPropertyName("Reading")]
        READING = 2,
    }
}
