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
    public class MembersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public MembersController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll() => Ok(await _db.Members.ToListAsync());

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Member m)
        {
            _db.Members.Add(m);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = m.Id }, m);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var mem = await _db.Members.FindAsync(id);
            if (mem == null) return NotFound();
            return Ok(mem);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, Member m)
        {
            var mem = await _db.Members.FindAsync(id);
            if (mem == null) return NotFound();
            mem.Name = m.Name;
            mem.Email = m.Email;
            mem.Phone = m.Phone;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
