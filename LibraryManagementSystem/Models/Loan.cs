using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Loan
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }

        public int MemberId { get; set; }
        [ForeignKey(nameof(MemberId))]
        public Member? Member { get; set; }

        public DateTime LoanDate { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        public bool IsReturned => ReturnedDate.HasValue;
    }
}
