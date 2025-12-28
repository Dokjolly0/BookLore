using BookLore.API.Enums;

namespace BookLore.API.Parsers
{
    public class BookFileExtensionParser
    {
        private static readonly Dictionary<string, (BookFileExtension Ext, BookFileType Type)> Lookup =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "pdf", (BookFileExtension.Pdf, BookFileType.Pdf) },
                { "epub", (BookFileExtension.Epub, BookFileType.Epub) },
                { "cbz", (BookFileExtension.Cbz, BookFileType.Cbx) },
                { "cbr", (BookFileExtension.Cbr, BookFileType.Cbx) },
                { "cb7", (BookFileExtension.Cb7, BookFileType.Cbx) },
                { "fb2", (BookFileExtension.Fb2, BookFileType.Fb2) },
            };

        public static BookFileExtension FromFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BookFileExtension.None;

            var ext = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(ext))
                return BookFileExtension.None;

            ext = ext.TrimStart('.');
            return Lookup.TryGetValue(ext, out var value) ? value.Ext : BookFileExtension.None;
        }

        public static BookFileType GetBookFileType(BookFileExtension extension) => Lookup.Values.First(v => v.Ext == extension).Type;
    }
}
