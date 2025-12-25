using System.Collections.Generic;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class KoboReadingStateWrapper
    {
        public required List<KoboReadingState> ReadingStates { get; set; }
    }
}
