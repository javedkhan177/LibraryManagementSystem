using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoansController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public LoansController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll() => Ok(await _db.Loans.Include(l => l.Book).Include(l => l.Member).ToListAsync());

        [HttpPost("checkout")]
        [Authorize]
        public async Task<IActionResult> Checkout(int bookId, int memberId, int days = 14)
        {
            var book = await _db.Books.FindAsync(bookId);
            var member = await _db.Members.FindAsync(memberId);

            if (book == null || member == null)
                return BadRequest("Invalid book or member");

            if (book.Copies <= 0)
                return BadRequest("No available copies");

            var loan = new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(days)
            };

            book.Copies -= 1;
            _db.Loans.Add(loan);

            await _db.SaveChangesAsync();
            return Ok(loan);
        }

        [HttpPost("return/{loanId}")]
        [Authorize]
        public async Task<IActionResult> Return(int loanId)
        {
            var loan = await _db.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null)
                return NotFound("Loan not found");

            if (loan.ReturnedDate != null)
                return BadRequest("Book already returned");

            // Mark as returned
            loan.ReturnedDate = DateTime.UtcNow;

            if (loan.Book != null)
                loan.Book.Copies += 1;

            // Check for overdue and create fine
            if (loan.DueDate.HasValue && loan.ReturnedDate > loan.DueDate)
            {
                var daysLate = (loan.ReturnedDate.Value.Date - loan.DueDate.Value.Date).Days;
                var amount = daysLate * 1.0m;

                var fine = new Fine
                {
                    LoanId = loan.Id,
                    Amount = amount,
                    IsPaid = false
                };

                _db.Fines.Add(fine);

                Console.WriteLine($"Fine created: LoanId={loan.Id}, DaysLate={daysLate}, Amount={amount}");
            }

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving loan/fine: {ex.Message}");
                return StatusCode(500, "An error occurred while returning the book.");
            }

            return Ok(loan);
        }

    }
}
