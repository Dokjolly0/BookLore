namespace BookLore.API.Models.DTOs.Requests
{
    public record PersonalRatingUpdateRequest(
        List<long> Ids,
        int? Rating
    );
}
