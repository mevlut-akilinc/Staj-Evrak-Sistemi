using Microsoft.EntityFrameworkCore;
using StajEvrakSistemi.Models;
using StajEvrakSistemi.Services;

namespace StajEvrakSistemi.Data;

/// <summary>
/// Development ortamında ilk açılışta varsayılan admin hesabını oluşturur.
/// Şifre koda yazılmaz; user-secrets'tan okunur:
/// dotnet user-secrets set "SeedAdmin:Password" "<şifre>"
/// </summary>
public class DbSeeder
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IConfiguration _config;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(AppDbContext db, IPasswordHasher hasher, IConfiguration config, ILogger<DbSeeder> logger)
    {
        _db = db;
        _hasher = hasher;
        _config = config;
        _logger = logger;
    }

    public async Task AdminOlusturAsync()
    {
        // Zaten bir admin varsa hiçbir şey yapma
        if (await _db.Admins.AnyAsync())
        {
            return;
        }

        // Şifre koddan değil, yapılandırmadan (Development'ta user-secrets) gelir
        var sifre = _config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(sifre))
        {
            _logger.LogWarning("Varsayılan admin oluşturulmadı: 'SeedAdmin:Password' ayarı yok. " +
                               "Ayarlamak için: dotnet user-secrets set \"SeedAdmin:Password\" \"<şifre>\"");
            return;
        }

        _db.Admins.Add(new Admin("admin", "admin@stajevrak.local", _hasher.Hashle(sifre)));
        await _db.SaveChangesAsync();
        _logger.LogInformation("Varsayılan admin hesabı oluşturuldu");
    }
}
