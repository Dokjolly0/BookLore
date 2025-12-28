using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class Shelf
    {
        public required long Id;
        public required string Name;
        public required string Icon;
        public required IconType IconType;
        public required Sort Sort;
        public required long UserId;
    }
}
