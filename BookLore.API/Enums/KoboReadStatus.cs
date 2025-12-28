using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum KoboReadStatus
    {
        [EnumMember(Value = "ReadyToRead")]
        ReadyToRead = 0,

        [EnumMember(Value = "Finished")]
        Finished = 1,

        [EnumMember(Value = "Reading")]
        Reading = 2
    }
}