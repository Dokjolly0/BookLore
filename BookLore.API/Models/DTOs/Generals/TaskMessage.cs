using BookLore.API.Enums;
using System.Text.Json.Serialization;

namespace BookLore.API.Models.DTOs.Generals
{
    public class TaskMessage
    {
        public string? TaskId { get; set; }

        public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;

        public string? Message { get; set; }

        public EventTaskType? TaskType { get; set; }

        public TaskStatus TaskStatus { get; set; }


        [JsonPropertyName("title")]
        public string? Title => TaskType?.GetTitle();

        [JsonPropertyName("cancellable")]
        public bool IsCancellable => TaskType != null && TaskType.Value.IsCancellable() == true;
    }
}
