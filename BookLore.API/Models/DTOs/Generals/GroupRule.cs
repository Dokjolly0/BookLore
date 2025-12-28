namespace BookLore.API.Models.DTOs.Generals
{
    public class GroupRule
    {
        public string? Name  { get; set; }
        public string? Type  { get; set; }
        public JoinType Join  { get; set; }
        public List<object>? Rules  { get; set; } // Can be either Rule or GroupRule
    }
}
