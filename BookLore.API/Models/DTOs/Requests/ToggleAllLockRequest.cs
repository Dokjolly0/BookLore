using BookLore.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class ToggleAllLockRequest
    {
        [Required]
        public required HashSet<long> BookIds { get; set; }

        // Custom logic for implement java Lock
        // View Lock enum Lock.Locked and Lock.Unlocked
        [Required]
        public required Lock Lock { get; set; }
    }
}
