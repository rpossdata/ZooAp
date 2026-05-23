namespace ZooAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        // Avatar stored as base64 data URL
        public string? AvatarData { get; set; }
        // Pending avatar awaiting owner approval
        public string? PendingAvatarData { get; set; }
        // Granular permissions (Wlasciciel always has all)
        public bool CanAdd { get; set; } = false;
        public bool CanEdit { get; set; } = false;
        public bool CanDelete { get; set; } = false;
    }
}
