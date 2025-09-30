namespace LibraryManagementSystem.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "Admin";
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
    }
}
