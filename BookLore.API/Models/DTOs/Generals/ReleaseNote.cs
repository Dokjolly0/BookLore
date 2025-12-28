namespace BookLore.API.Models.DTOs.Generals
{
    public record ReleaseNote (
        string Version, 
        string Name, 
        string Changelog, 
        string Url, 
        DateTime PublishedAt
    ) { }
}
