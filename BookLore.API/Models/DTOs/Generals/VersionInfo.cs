namespace BookLore.API.Models.DTOs.Generals
{
    // ToString(), Equals(), GetHashCode() is alredy implemented
    public record VersionInfo(string Current, string Latest);
}
