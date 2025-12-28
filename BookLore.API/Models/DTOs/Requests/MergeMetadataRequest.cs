using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Requests
{
    public class MergeMetadataRequest
    {
        public MergeMetadataType MetadataType { get; set; }
        public List<string> TargetValues { get; set; } = [];
        public List<string> ValuesToMerge { get; set; } = [];
    }
}
