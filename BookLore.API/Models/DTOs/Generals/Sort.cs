using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class Sort
    {
        public string? Field { get; set; }
        public SortDirection Sirection { get; set; }
    }
}
