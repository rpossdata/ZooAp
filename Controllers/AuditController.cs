using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZooAPI.Data;

namespace ZooAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Wlasciciel")]
    public class AuditController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/audit?page=1&pageSize=50&search=...&entityType=...
        [HttpGet]
        public async Task<IActionResult> GetLogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? search = null,
            [FromQuery] string? entityType = null)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(l =>
                    l.Username.Contains(search) ||
                    l.Action.Contains(search) ||
                    (l.EntityName != null && l.EntityName.Contains(search)) ||
                    (l.Details != null && l.Details.Contains(search)));

            if (!string.IsNullOrWhiteSpace(entityType))
                query = query.Where(l => l.EntityType == entityType);

            var total = await query.CountAsync();

            var logs = await query
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new
                {
                    l.Id,
                    l.Username,
                    l.Action,
                    l.EntityType,
                    l.EntityName,
                    l.Details,
                    l.Timestamp
                })
                .ToListAsync();

            return Ok(new { total, page, pageSize, logs });
        }

        // DELETE /api/audit  – clear all logs (owner only)
        [HttpDelete]
        public async Task<IActionResult> ClearLogs()
        {
            _context.AuditLogs.RemoveRange(_context.AuditLogs);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
