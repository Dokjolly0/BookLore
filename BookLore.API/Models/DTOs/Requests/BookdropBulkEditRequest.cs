using BookLore.API.Validations;

namespace BookLore.API.Models.DTOs.Requests
{
    public class BookdropBulkEditRequest
    {
        [Null(ErrorMessage = "Fields are required.")]
        public required BookMetadata Fields { get; set; }

        [Null(ErrorMessage = "EnabledFields are required.")]
        public required HashSet<string> EnabledFields { get; set; }

        public bool MergeArrays { get; set; }
        public bool SelectAll { get; set; }
        public List<long> ExcludeIds { get; set; } = [];
        public List<long> SelectedIds { get; set; } = [];
    }
}
