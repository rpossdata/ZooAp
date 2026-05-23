using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ZooAPI.Data;

namespace ZooAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private const int MaxBase64Length = 300_000; // ~225KB image limit

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/profile/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return NotFound();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Role,
                user.AvatarData,
                HasPendingAvatar = user.PendingAvatarData != null
            });
        }

        // PUT /api/profile/avatar  – upload new pending avatar
        [HttpPut("avatar")]
        public async Task<IActionResult> UploadAvatar([FromBody] AvatarUploadDto dto)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.AvatarData))
                return BadRequest("Brak danych obrazu.");

            if (dto.AvatarData.Length > MaxBase64Length)
                return BadRequest("Obraz jest za duży (max 225 KB).");

            if (!dto.AvatarData.StartsWith("data:image/"))
                return BadRequest("Nieprawidłowy format obrazu.");

            user.PendingAvatarData = dto.AvatarData;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Zdjęcie przesłane – oczekuje na zatwierdzenie przez właściciela." });
        }

        // DELETE /api/profile/avatar  – cancel pending request
        [HttpDelete("avatar/pending")]
        public async Task<IActionResult> CancelPending()
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return NotFound();

            user.PendingAvatarData = null;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class AvatarUploadDto
    {
        public string AvatarData { get; set; } = string.Empty;
    }
}
