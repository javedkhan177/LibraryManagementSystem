using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public FinesController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Fines.Include(f => f.Loan).ThenInclude(l => l.Member).ToListAsync());

        [HttpPost("pay/{fineId}")]
        [Authorize]
        public async Task<IActionResult> PayFine(int fineId)
        {
            var fine = await _db.Fines.FindAsync(fineId);
            if (fine == null) return NotFound();
            fine.IsPaid = true;
            await _db.SaveChangesAsync();
            return Ok(fine);
        }
    }
}
