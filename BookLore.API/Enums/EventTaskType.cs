using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EventTaskType
    {
        MetadataRefresh = 0
    }

    public static class EventTaskTypeExtensions
    {
        // syntactic sugar - Il "this" dice al compilatore: 
        // "Aggiungi questo metodo a ogni variabile di tipo EventTaskType"
        public static string GetTitle(this EventTaskType type) => EventTaskTypeMetadata.Get(type).Title;
        public static bool IsCancellable(this EventTaskType type) => EventTaskTypeMetadata.Get(type).Cancellable;
    }

    public static class EventTaskTypeMetadata
    {
        public record Info
        (
            string Title,
            bool Cancellable
        );

        private static readonly Dictionary<EventTaskType, Info> Map = new()
        {
            {
                EventTaskType.MetadataRefresh,
                new Info
                (
                    Title: "Metadata Refresh",
                    Cancellable: true
                )
            }
        };

        public static Info Get(EventTaskType type) => Map[type];
    }
}
