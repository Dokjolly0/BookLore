using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BookLore.API.Models.DTOs.Requests
{
    public class FileMoveRequest
    {
        public HashSet<long> BookIds { get; set; } = [];
        public List<Move> Moves { get; set; } = [];
    }

    public class Move
    {
        public long BookId { get; set; }
        public long TargetLibraryId { get; set; }
        public long TargetLibraryPathId { get; set; }
    }
}
