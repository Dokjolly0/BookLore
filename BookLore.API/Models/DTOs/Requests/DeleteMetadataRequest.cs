using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Requests
{
    public class DeleteMetadataRequest
    {
        public required MergeMetadataType MetadataType;
        public required List<string> ValuesToDelete { get; set; }
    }
}
