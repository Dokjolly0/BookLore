using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Entities
{
    public class BookLoreUser
    {
        public long Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required bool IsDefaultPassword { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public ProvisioningMethod ProvisioningMethod { get; set; }
        public required DateTime CreatedAt { get; set; }
        public UserPermissionsEntity? Permissions { get; set; }
        public HashSet<ShelfEntity>? Shelves { get; set; }
        public ICollection<LibraryEntity>? Libraries { get; set; }
        public HashSet<UserSettingEntity>? Settings { get; set; }
        public KoreaderUserEntity? KoreaderUser { get; set; }
        public HashSet<ReadingSessionEntity> ReadingSessions { get; set; } = [];

        public void prePersist()
        {
            this.CreatedAt = DateTime.Now;
        }
    }
}
