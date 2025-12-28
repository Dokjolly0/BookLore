using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class FetchedProposal
    {
        public long ProposalId  { get; set; }
        public string? TaskId  { get; set; }
        public long BookId  { get; set; }
        public DateTimeOffset FetchedAt  { get; set; }
        public DateTimeOffset ReviewedAt  { get; set; }
        public string? ReviewerUserId  { get; set; }
        public FetchedMetadataProposalStatus Status  { get; set; }
        public BookMetadata? MetadataJson  { get; set; }
    }
}
