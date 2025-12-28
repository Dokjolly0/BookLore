namespace BookLore.API.Models.DTOs.Generals
{
    public class MetadataBatchProgressNotification
    {
        public string? TaskId  { get; set; }
        public int Completed  { get; set; }
        public int Total  { get; set; }
        public string? Message  { get; set; }
        public string? Status  { get; set; }
        public bool IsReview  { get; set; }
    }
}
