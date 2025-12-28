namespace BookLore.API.Enums
{
    public static class ShelfTypeExtensions
    {
        public static string GetName(this ShelfType type)
            => ShelfTypeMetadata.Get(type).Name;

        public static string GetIcon(this ShelfType type)
            => ShelfTypeMetadata.Get(type).Icon;
    }
}
