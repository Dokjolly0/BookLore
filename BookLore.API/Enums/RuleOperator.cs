using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RuleOperator
    {
        [JsonPropertyName("equals")]
        Equals,

        [JsonPropertyName("not_equals")]
        NotEquals,

        [JsonPropertyName("contains")]
        Contains,

        [JsonPropertyName("does_not_contain")]
        DoesNotContain,

        [JsonPropertyName("starts_with")]
        StartsWith,

        [JsonPropertyName("ends_with")]
        EndsWith,

        [JsonPropertyName("greater_than")]
        GreaterThan,

        [JsonPropertyName("greater_than_equal_to")]
        GreaterThanEqualTo,

        [JsonPropertyName("less_than")]
        LessThan,

        [JsonPropertyName("less_than_equal_to")]
        LessThanEqualTo,

        [JsonPropertyName("in_between")]
        InBetween,

        [JsonPropertyName("is_empty")]
        IsEmpty,

        [JsonPropertyName("is_not_empty")]
        IsNotEmpty,

        [JsonPropertyName("includes_any")]
        IncludesAny,

        [JsonPropertyName("excludes_all")]
        ExcludesAll,

        [JsonPropertyName("includes_all")]
        IncludesAll
    }
}
