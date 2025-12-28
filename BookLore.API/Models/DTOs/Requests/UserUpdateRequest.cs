namespace BookLore.API.Models.DTOs.Requests
{
    public class UserUpdateRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public Permissions? Permissions { get; set; }
        public List<long>? AssignedLibraries { get; set; }
    }

    public class Permissions
    {
        public bool IsAdmin { get; set; }
        public bool CanUpload { get; set; }
        public bool CanDownload { get; set; }
        public bool CanEditMetadata { get; set; }
        public bool CanManageLibrary { get; set; }
        public bool CanEmailBook { get; set; }
        public bool CanDeleteBook { get; set; }
        public bool CanAccessOpds { get; set; }
        public bool CanSyncKoReader { get; set; }
        public bool CanSyncKobo { get; set; }
        public bool CanManageMetadataConfig { get; set; }
        public bool CanAccessBookdrop { get; set; }
        public bool CanAccessLibraryStats { get; set; }
        public bool CanAccessUserStats { get; set; }
        public bool CanAccessTaskManager { get; set; }
        public bool CanManageGlobalPreferences { get; set; }
        public bool CanManageIcons { get; set; }
    }
}
