using BookLore.API.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BookLore.API.Models.DTOs.Requests
{
    public class TaskCreateRequest
    {
        public required string TaskId { get; set; }
        public required TaskType TaskType { get; set; }
        public bool TriggeredByCron { get; set; }

        [JsonProperty("options")]
        public JObject? Options { get; set; }

        public T? GetOptions<T>() where T : class
        {
            if (Options == null) return null;
            return Options.ToObject<T>();
        }
    }
}
