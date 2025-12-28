using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BookLore.API.Models.DTOs.Requests
{
    public class BulkMetadataUpdateRequest
    {
        public HashSet<long> BookIds { get; set; } = [];
        public HashSet<string> Authors { get; set; } = [];
        public bool ClearAuthors { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public bool ClearPublisher { get; set; }
        public string Language { get; set; } = string.Empty;
        public bool ClearLanguage { get; set; }
        public string SeriesName { get; set; } = string.Empty;
        public bool ClearSeriesName { get; set; }
        public int SeriesTotal { get; set; }
        public bool ClearSeriesTotal { get; set; }
        public LocalDate PublishedDate { get; set; }
        public bool ClearPublishedDate { get; set; }
        public HashSet<string> Genres { get; set; } = [];
        public bool ClearGenres { get; set; }
        public HashSet<string> Moods { get; set; } = [];
        public bool ClearMoods { get; set; }
        public HashSet<string> Tags { get; set; } = [];
        public bool ClearTags { get; set; }
        public bool MergeCategories { get; set; }
        public bool MergeMoods { get; set; }
        public bool MergeTags { get; set; }
    }
}
