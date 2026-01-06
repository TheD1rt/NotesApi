using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using System.Security.Claims;

namespace NotesApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("notes")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public NotesController(AppDbContext db) => _db = db;

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (idClaim != null && int.TryParse(idClaim.Value, out int userId))
                return userId;
            throw new UnauthorizedAccessException();
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            var userId = GetCurrentUserId();
            return Ok(await _db.Notes.Where(n => n.UserId == userId).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] Note note)
        {
            note.UserId = GetCurrentUserId();
            note.Id = 0;
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            return Created($"/notes/{note.Id}", note);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] Note updatedNote)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note == null) return NotFound();

            
            if (note.UserId != GetCurrentUserId()) return Forbid();

            note.Content = updatedNote.Content;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note == null) return NotFound();
            if (note.UserId != GetCurrentUserId()) return Forbid();

            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}