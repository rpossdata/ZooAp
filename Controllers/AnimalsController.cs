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
    public class AnimalsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnimalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool HasPerm(string claim) =>
            User.FindFirstValue(claim)?.Equals("True", StringComparison.OrdinalIgnoreCase) == true;

        private async Task Log(string action, string entityName, string? details = null)
        {
            var username = User.FindFirstValue(ClaimTypes.Name) ?? "nieznany";
            _context.AuditLogs.Add(new AuditLog
            {
                Username = username,
                Action = action,
                EntityType = "Inwentarz",
                EntityName = entityName,
                Details = details,
                Timestamp = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals()
        {
            return await _context.Animals.ToListAsync();
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Animal>> GetAnimal(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();
            return animal;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Animal>> CreateAnimal(Animal animal)
        {
            if (!HasPerm("CanAdd"))
                return Forbid();

            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();
            await Log("Dodano", animal.Name, $"Kategoria: {animal.Category}, Ilość: {animal.Quantity} {animal.Unit}");
            return CreatedAtAction(nameof(GetAnimal), new { id = animal.Id }, animal);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateAnimal(int id, Animal animal)
        {
            if (!HasPerm("CanEdit"))
                return Forbid();

            if (id != animal.Id) return BadRequest();

            _context.Entry(animal).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                await Log("Edytowano", animal.Name, $"Kategoria: {animal.Category}, Ilość: {animal.Quantity} {animal.Unit}");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Animals.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            if (!HasPerm("CanDelete"))
                return Forbid();

            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();

            _context.Animals.Remove(animal);
            await _context.SaveChangesAsync();
            await Log("Usunięto", animal.Name, $"Kategoria: {animal.Category}");

            return NoContent();
        }
    }
}
