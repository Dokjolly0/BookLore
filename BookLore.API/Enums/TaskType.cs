using System.Text.Json.Serialization;

namespace BookLore.API.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskType
    {
        ClearCbxCache = 0,
        ClearPdfCache = 1,
        RefreshLibraryMetadata = 2,
        UpdateBookRecommendations = 3,
        CleanupDeletedBooks = 4,
        SyncLibraryFiles = 5,
        CleanupTempMetadata = 6,
        RefreshMetadataManual = 7,
    }

    public static class TaskTypeExtensions
    {
        public static bool IsParallel(this TaskType type) => TaskTypeMetadata.Get(type).Parallel;
        public static bool IsAsync(this TaskType type) => TaskTypeMetadata.Get(type).Async;
        public static bool IsCronSupported(this TaskType type) => TaskTypeMetadata.Get(type).CronSupported;
        public static bool IsHiddenFromUI(this TaskType type) => TaskTypeMetadata.Get(type).HiddenFromUI;
        public static string GetName(this TaskType type) => TaskTypeMetadata.Get(type).Name;
        public static string GetDescription(this TaskType type) => TaskTypeMetadata.Get(type).Description;
    }

    public static class TaskTypeMetadata
    {
        public record Info
        (
            bool Parallel,
            bool Async,
            bool CronSupported,
            bool HiddenFromUI,
            string Name,
            string Description
        );

        private static readonly Dictionary<TaskType, Info> Map = new()
        {
            {
                TaskType.ClearCbxCache,
                new Info
                (
                    Parallel: false,
                    Async: false,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Clear CBX Cache",
                    Description: "Clears temporarily extracted comic book files used by the reader."
                )
            },
            {
                TaskType.ClearPdfCache,
                new Info
                (
                    Parallel: false,
                    Async: false,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Clear PDF Cache",
                    Description: "Clears temporarily generated images used by the streaming PDF reader."
                )
            },
            {
                TaskType.RefreshLibraryMetadata,
                new Info
                (
                    Parallel: false,
                    Async: true,
                    CronSupported: false,
                    HiddenFromUI: false,
                    Name: "Refresh Metadata",
                    Description: "Re-reads book information (title, author, cover, etc.) from your files and updates the Booklore database."
                )
            },
            {
                TaskType.UpdateBookRecommendations,
                new Info
                (
                    Parallel: false,
                    Async: true,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Update Book Recommendations",
                    Description: "Analyzes your library to generate personalized book recommendations based on the books you own."
                )
            },
            {
                TaskType.CleanupDeletedBooks,
                new Info
                (
                    Parallel: false,
                    Async: false,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Cleanup Deleted Books",
                    Description: "Permanently removes database entries for books you previously deleted from your libraries."
                )
            },
            {
                TaskType.SyncLibraryFiles,
                new Info
                (
                    Parallel: false,
                    Async: false,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Sync Library Files",
                    Description: "Scans your library folders to detect new books and removes entries for files that no longer exist."
                )
            },
            {
                TaskType.CleanupTempMetadata,
                new Info
                (
                    Parallel: false,
                    Async: false,
                    CronSupported: true,
                    HiddenFromUI: false,
                    Name: "Cleanup Temporary Metadata",
                    Description: "Removes temporary metadata files created during the bookdrop and manual metadata review processes."
                )
            },
            {
                TaskType.RefreshMetadataManual,
                new Info
                (
                    Parallel: false,
                    Async: true,
                    CronSupported: false,
                    HiddenFromUI: true,
                    Name: "Refresh Metadata",
                    Description: "Updates metadata information for your selected books."
                )
            }
        };

        public static Info Get(TaskType type) => Map[type];
    }
}
