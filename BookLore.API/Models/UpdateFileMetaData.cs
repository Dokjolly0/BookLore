namespace BookLore.API.Models
{
    public class UpdateFileMetaData
    {
        public string? Title { get; set; }
        public HashSet<List<string>>? Authors { get; set; }
    }
}
