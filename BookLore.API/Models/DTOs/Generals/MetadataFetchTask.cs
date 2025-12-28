using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class MetadataFetchTask
    {
        public string? Id { get; set; }
        public MetadataFetchTaskStatus Status  { get; set; }
        public int Completed  { get; set; }
        public int TotalBooks  { get; set; }
        public DateTimeOffset StartedAt  { get; set; }
        public DateTimeOffset CompletedAt  { get; set; }
        public long InitiatedBy  { get; set; }
        public List<FetchedProposal>? Proposals  { get; set; }
    }
}
