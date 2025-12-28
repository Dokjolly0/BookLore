namespace BookLore.API.Models.DTOs.Requests
{
    public record ReadStatusUpdateRequest(
        List<long> Ids,
        string? Status
    );
}
