using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; } = null!;

        [MaxLength(150)]
        public string? Author { get; set; }

        public string? ISBN { get; set; }

        public int Year { get; set; }

        public int Copies { get; set; } = 1;
    }
}
