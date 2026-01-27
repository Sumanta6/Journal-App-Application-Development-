using System.ComponentModel.DataAnnotations;

namespace Journalix.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PinHash { get; set; } = string.Empty;

        public int AutoLockMinutes { get; set; } = 0; // 0 = Disabled

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
