using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Username { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "Admin";

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
    }
}
