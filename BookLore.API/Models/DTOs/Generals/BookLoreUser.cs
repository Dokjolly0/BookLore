using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class BookLoreUser
    {
        public long Id { get; set; }
        public string? Username { get; set; }
        public bool IsDefaultPassword { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public ProvisioningMethod ProvisioningMethod { get; set; }
        public List<Library>? AssignedLibraries { get; set; }
        public UserPermissions? Permissions { get; set; }
        public UserSettings? UserSettings { get; set; }
    }

    public class UserPermissions
    {
        public bool IsAdmin { get; set; }
        public bool CanUpload { get; set; }
        public bool CanDownload { get; set; }
        public bool CanEditMetadata { get; set; }
        public bool CanManageLibrary { get; set; }
        public bool CanSyncKoReader { get; set; }
        public bool CanSyncKobo { get; set; }
        public bool CanEmailBook { get; set; }
        public bool CanDeleteBook { get; set; }
        public bool CanAccessOpds { get; set; }
        public bool CanManageMetadataConfig { get; set; }
        public bool CanAccessBookdrop { get; set; }
        public bool CanAccessLibraryStats { get; set; }
        public bool CanAccessUserStats { get; set; }
        public bool CanAccessTaskManager { get; set; }
        public bool CanManageGlobalPreferences { get; set; }
        public bool CanManageIcons { get; set; }
        public bool IsDemoUser { get; set; }
    }

    public class UserSettings
    {
        public PerBookSetting? PerBookSetting { get; set; }
        public PdfReaderSetting? PdfReaderSetting { get; set; }
        public NewPdfReaderSetting? NewPdfReaderSetting { get; set; }
        public EpubReaderSetting? EpubReaderSetting { get; set; }
        public CbxReaderSetting? CbxReaderSetting { get; set; }
        public SidebarSortOption? SidebarLibrarySorting { get; set; }
        public SidebarSortOption? SidebarShelfSorting { get; set; }
        public SidebarSortOption? SidebarMagicShelfSorting { get; set; }
        public EntityViewPreferences? EntityViewPreferences { get; set; }
        public List<TableColumnPreference>? TableColumnPreference { get; set; }
        public string? FilterMode { get; set; }
        public string? FilterSortingMode { get; set; }
        public string? MetadataCenterViewMode { get; set; }
        public bool KoReaderEnabled { get; set; }
        public bool EnableSeriesView { get; set; }
        public DashboardConfig? DashboardConfig { get; set; }
    }

    public class TableColumnPreference
    {
        public string? Field { get; set; }
        public bool Visible { get; set; }
        public int Order { get; set; }
    }

    public class EntityViewPreferences
    {
        public GlobalPreferences? Global { get; set; }
        public List<OverridePreference>? Overrides { get; set; }
    }

    public class GlobalPreferences
    {
        public string? SortKey { get; set; }
        public string? SortDir { get; set; }
        public string? View { get; set; }
        public float CoverSize { get; set; }
        public bool SeriesCollapsed { get; set; }
    }

    public class OverridePreference
    {
        public string? EntityType { get; set; }
        public long EntityId { get; set; }
        public OverrideDetails? Preferences { get; set; }
    }

    public class OverrideDetails
    {
        public string? SortKey { get; set; }
        public string? SortDir { get; set; }
        public string? View { get; set; }
        public bool SeriesCollapse { get; set; }
    }

    public class EpubReaderSetting
    {
        public string? Theme { get; set; }
        public string? Font { get; set; }
        public int FontSize { get; set; }
        public float LetterSpacing { get; set; }
        public float LineHeight { get; set; }
        public string? Flow { get; set; }
        public string? Spread { get; set; }
    }

    public class PdfReaderSetting
    {
        public string? PageSpread { get; set; }
        public string? PageZoom { get; set; }
    }

    public class CbxReaderSetting
    {
        public CbxPageSpread PageSpread { get; set; }
        public CbxPageViewMode PageViewMode { get; set; }
        public CbxPageFitMode FitMode { get; set; }
        public CbxPageScrollMode ScrollMode { get; set; }
        public CbxBackgroundColor BackgroundColor { get; set; }
    }

    public class NewPdfReaderSetting
    {
        public NewPdfPageSpread PageSpread { get; set; }
        public NewPdfPageViewMode PageViewMode { get; set; }
    }

    public class PerBookSetting
    {
        public GlobalOrIndividual Pdf { get; set; }
        public GlobalOrIndividual Epub { get; set; }
        public GlobalOrIndividual Cbx { get; set; }
    }

    public class DashboardConfig
    {
        public required List<ScrollerConfig> Scrollers { get; set; }
    }

    public class ScrollerConfig
    {
        public string? Id { get; set; }
        public string? Type { get; set; }
        public string? Title { get; set; }
        public bool Enabled { get; set; }
        public int Order { get; set; }
        public int MaxItems { get; set; }
        public long MagicShelfId { get; set; }
        public string? SortField { get; set; }
        public string? SortDirection { get; set; }
    }
}
