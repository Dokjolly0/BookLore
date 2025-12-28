namespace BookLore.API.Enums
{
    public enum ParsingStatus
    {
        ParsedNewBook = 0,
        ExistingBookNoForcedUpdate = 1,
        ExistingBookForcedUpdate = 2,
        FailedToPareBook = 3,
    }
}
