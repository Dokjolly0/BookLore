using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BookLore.API.Models.DTOs.Requests
{
    public class ShelvesAssignmentRequest
    {
        public HashSet<long> BookIds { get; set; } = [];
        public HashSet<long> ShelvesToAssign { get; set; } = [];
        public HashSet<long> ShelvesToUnassign { get; set; } = [];
    }
}
