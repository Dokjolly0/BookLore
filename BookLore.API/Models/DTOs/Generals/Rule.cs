namespace BookLore.API.Models.DTOs.Generals
{
    public class Rule
    {
        public string? Type { get; set; }
        public RuleField Field { get; set; }
        public RuleOperator Operator { get; set; }
        public object? Value { get; set; }
        public object? ValueStart { get; set; }
        public object? ValueEnd { get; set; }
    }
}
