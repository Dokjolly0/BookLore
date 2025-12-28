namespace BookLore.API.Models.DTOs.Requests
{
    public class FileUploadRequest
    {
        public required string LibraryId { get; set; }
        public required string FilePath { get; set; }
        public required MultipartFile File { get; set; }
    }
}
