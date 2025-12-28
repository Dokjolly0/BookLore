namespace BookLore.API.Models.DTOs.Generals
{
    public class KoreaderUser
    {
        public long Id  { get; set; }
        public string? Username  { get; set; }
        public string? Password  { get; set; }
        public string? PasswordMD5  { get; set; }
        public bool SyncEnabled  { get; set; }
    }
}
