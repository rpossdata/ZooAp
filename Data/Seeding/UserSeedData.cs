using Microsoft.EntityFrameworkCore;
using ZooAPI.Models;

namespace ZooAPI.Data.Seeding;

/// <summary>
/// Gwarantuje konta testowe z znanymi hasłami (niezależnie od hashy w migracji EF).
/// </summary>
public static class UserSeedData
{
    private static readonly (string Username, string Password, string Role)[] SeedUsers =
    {
        ("admin", "admin123", "Wlasciciel"),
        ("doktor", "doktor123", "Lekarz"),
        ("pracownik", "pracownik123", "Pracownik"),
    };

    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        foreach (var (username, password, role) in SeedUsers)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            var hash = BCrypt.Net.BCrypt.HashPassword(password);

            if (user is null)
            {
                context.Users.Add(new User
                {
                    Username = username,
                    PasswordHash = hash,
                    Role = role,
                });
            }
            else if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                // Migracja mogła zapisać inny hash – przywracamy znane hasło testowe
                user.PasswordHash = hash;
            }
        }

        await context.SaveChangesAsync();
    }
}
