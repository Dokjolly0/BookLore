namespace BookLore.API.Models.DTOs.Generals
{
    public class BookViewerSettings
    {
        public PdfViewerPreferences? PdfSettings { get; set; }
        public NewPdfViewerPreferences? NewPdfSettings { get; set; }
        public EpubViewerPreferences? EpubSettings { get; set; }
        public CbxViewerPreferences? CbxSettings { get; set; }
    }
}
