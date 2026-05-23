using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ZooAPI.Data;
using ZooAPI.Models;

namespace ZooAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Wlasciciel")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task Log(string action, string entityName, string? details = null)
        {
            var username = User.FindFirstValue(ClaimTypes.Name) ?? "nieznany";
            _context.AuditLogs.Add(new AuditLog
            {
                Username = username,
                Action = action,
                EntityType = "Użytkownicy",
                EntityName = entityName,
                Details = details,
                Timestamp = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        // GET /api/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role,
                    u.AvatarData,
                    HasPendingAvatar = u.PendingAvatarData != null,
                    u.CanAdd,
                    u.CanEdit,
                    u.CanDelete
                })
                .ToListAsync();
            return Ok(users);
        }

        // POST /api/users
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return Conflict("Uzytkownik o tej nazwie juz istnieje.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                CanAdd = dto.CanAdd,
                CanEdit = dto.CanEdit,
                CanDelete = dto.CanDelete
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await Log("Dodano użytkownika", dto.Username, $"Rola: {dto.Role}");
            return Ok(new { user.Id, user.Username, user.Role, user.AvatarData,
                HasPendingAvatar = false, user.CanAdd, user.CanEdit, user.CanDelete });
        }

        // PUT /api/users/{id}/role
        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var oldRole = user.Role;
            user.Role = dto.Role;
            await _context.SaveChangesAsync();
            await Log("Zmieniono rolę", user.Username, $"{oldRole} → {dto.Role}");
            return Ok(new { user.Id, user.Username, user.Role, user.AvatarData,
                HasPendingAvatar = user.PendingAvatarData != null, user.CanAdd, user.CanEdit, user.CanDelete });
        }

        // PUT /api/users/{id}/permissions
        [HttpPut("{id}/permissions")]
        public async Task<IActionResult> UpdatePermissions(int id, [FromBody] UpdatePermissionsDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            if (user.Role == "Wlasciciel")
                return BadRequest("Właściciel zawsze ma wszystkie uprawnienia.");

            user.CanAdd    = dto.CanAdd;
            user.CanEdit   = dto.CanEdit;
            user.CanDelete = dto.CanDelete;
            await _context.SaveChangesAsync();
            await Log("Zmieniono uprawnienia", user.Username,
                $"Dodawanie: {dto.CanAdd}, Edycja: {dto.CanEdit}, Usuwanie: {dto.CanDelete}");
            return Ok(new { user.Id, user.Username, user.Role, user.AvatarData,
                HasPendingAvatar = user.PendingAvatarData != null, user.CanAdd, user.CanEdit, user.CanDelete });
        }

        // PUT /api/users/{id}/password
        [HttpPut("{id}/password")]
        public async Task<IActionResult> UpdatePassword(int id, [FromBody] UpdatePasswordDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            await Log("Zresetowano hasło", user.Username);
            return NoContent();
        }

        // DELETE /api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var callerName = User.Identity?.Name;
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.Username == callerName)
                return BadRequest("Nie mozesz usunac wlasnego konta.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            await Log("Usunięto użytkownika", user.Username, $"Rola: {user.Role}");
            return NoContent();
        }

        // GET /api/users/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var animals = await _context.Animals.ToListAsync();
            var totalItems = animals.Count;
            var bydloSzt = animals.Where(a => a.Category == "Bydło" || a.Category == "Trzoda chlewna" || a.Category == "Drób").Sum(a => a.Quantity);
            var uprawyKg = animals.Where(a => a.Category == "Uprawy" || a.Category == "Pasza")
                .Sum(a => a.Mass > 0 ? a.Mass * a.Quantity : (a.Unit == "kg" ? a.Quantity : (a.Unit == "t" ? a.Quantity * 1000 : 0)));

            var byCategory = animals
                .GroupBy(a => a.Category)
                .Select(g => new { category = g.Key, count = g.Count(), totalQty = g.Sum(a => a.Quantity) })
                .OrderByDescending(x => x.count)
                .ToList();

            var userCount = await _context.Users.CountAsync();
            var pendingAvatarCount = await _context.Users.CountAsync(u => u.PendingAvatarData != null);

            return Ok(new
            {
                totalItems,
                bydloSzt,
                uprawyKg,
                userCount,
                pendingAvatarCount,
                byCategory
            });
        }

        // GET /api/users/pending-avatars
        [HttpGet("pending-avatars")]
        public async Task<IActionResult> GetPendingAvatars()
        {
            var pending = await _context.Users
                .Where(u => u.PendingAvatarData != null)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role,
                    u.AvatarData,
                    u.PendingAvatarData
                })
                .ToListAsync();
            return Ok(pending);
        }

        // PUT /api/users/{id}/approve-avatar
        [HttpPut("{id}/approve-avatar")]
        public async Task<IActionResult> ApproveAvatar(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            if (user.PendingAvatarData == null)
                return BadRequest("Brak oczekujacego avatara.");

            user.AvatarData = user.PendingAvatarData;
            user.PendingAvatarData = null;
            await _context.SaveChangesAsync();
            await Log("Zatwierdzono avatar", user.Username);
            return Ok(new { user.Id, user.AvatarData });
        }

        // PUT /api/users/{id}/reject-avatar
        [HttpPut("{id}/reject-avatar")]
        public async Task<IActionResult> RejectAvatar(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.PendingAvatarData = null;
            await _context.SaveChangesAsync();
            await Log("Odrzucono avatar", user.Username);
            return NoContent();
        }
    }
}
