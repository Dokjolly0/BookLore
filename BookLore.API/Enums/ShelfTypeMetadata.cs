namespace BookLore.API.Enums
{
    public static class ShelfTypeMetadata
    {
        public record Info
        (
            string Name,
            string Icon
        );

        private static readonly Dictionary<ShelfType, Info> Map = new()
        {
            {
                ShelfType.Kobo,
                new Info(
                    Name: "Kobo",
                    Icon: "pi pi-tablet"
                )
            }
        };

        public static Info Get(ShelfType type) => Map[type];
    }
}
