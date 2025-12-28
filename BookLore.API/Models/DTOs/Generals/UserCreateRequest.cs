namespace BookLore.API.Models.DTOs.Generals
{
    public class UserCreateRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public bool PermissionUpload { get; set; }
        public bool PermissionDownload { get; set; }
        public bool PermissionEditMetadata { get; set; }
        public bool PermissionManageLibrary { get; set; }
        public bool PermissionEmailBook { get; set; }
        public bool PermissionDeleteBook { get; set; }
        public bool PermissionAccessOpds { get; set; }
        public bool PermissionSyncKoreader { get; set; }
        public bool PermissionSyncKobo { get; set; }
        public bool PermissionAdmin { get; set; }
        public bool PermissionManageMetadataConfig { get; set; }
        public bool PermissionAccessBookdrop { get; set; }
        public bool PermissionAccessLibraryStats { get; set; }
        public bool PermissionAccessUserStats { get; set; }
        public bool PermissionAccessTaskManager { get; set; }
        public bool PermissionManageGlobalPreferences { get; set; }
        public bool PermissionManageIcons { get; set; }
        public HashSet<long>? SelectedLibraries { get; set; }
    }
}
