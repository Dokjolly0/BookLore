namespace BookLore.API.Models.DTOs.Requests
{
    using System.ComponentModel.DataAnnotations;

    public record OpdsUserV2UpdateRequest
    (
        [property: Required(ErrorMessage = "Sort order is required")]
        OpdsSortOrder SortOrder
    );
}
