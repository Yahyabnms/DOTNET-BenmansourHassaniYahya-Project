using System.Data;
using System.Security.Claims;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize(Policy = AppPolicies.ManageSettings)]
public class SettingsController(
    ApplicationDbContext context,
    IPasswordHasher<Utilisateur> passwordHasher,
    IWebHostEnvironment environment,
    ILogger<SettingsController> logger) : Controller
{
    private static readonly string[] AllowedRoles = [AppRoles.Admin, AppRoles.Pharmacien, AppRoles.Employe];

    [HttpGet]
    public async Task<IActionResult> Index(string section = "pharmacy")
    {
        var values = await context.ParametresSysteme.AsNoTracking()
            .ToDictionaryAsync(setting => setting.Cle, setting => setting.Valeur);
        var model = new SettingsPageViewModel
        {
            Pharmacy = new PharmacySettingsViewModel
            {
                Name = Get(values, "Pharmacy.Name", "Pharma Manager"),
                Address = Get(values, "Pharmacy.Address"),
                Phone = Get(values, "Pharmacy.Phone"),
                Email = Get(values, "Pharmacy.Email"),
                LogoPath = Get(values, "Pharmacy.LogoPath")
            },
            Stock = new StockSettingsViewModel
            {
                MinimumThreshold = ReadInt(values, "Stock.MinimumThreshold", 10),
                EnableOutOfStockAlerts = ReadBool(values, "Stock.EnableOutOfStockAlerts", true),
                ExpiryAlertDays = ReadInt(values, "Stock.ExpiryAlertDays", 30)
            },
            Sales = new SalesSettingsViewModel
            {
                Currency = Get(values, "Sales.Currency", "MAD"),
                PaymentModes = Get(values, "Sales.PaymentModes", "Espèces,Carte bancaire,Chèque,Assurance"),
                InvoicePrefix = Get(values, "Sales.InvoicePrefix", "V"),
                InvoiceNumberLength = ReadInt(values, "Sales.InvoiceNumberLength", 4)
            },
            Appearance = new AppearanceSettingsViewModel
            {
                PrimaryColor = Get(values, "Appearance.PrimaryColor", "#1769aa"),
                AccentColor = Get(values, "Appearance.AccentColor", "#27a8ce"),
                CompactSidebar = ReadBool(values, "Appearance.CompactSidebar", false)
            },
            Security = new SecuritySettingsViewModel
            {
                SessionDurationHours = ReadInt(values, "Security.SessionDurationHours", 8)
            },
            Users = await context.Utilisateurs.AsNoTracking().OrderBy(user => user.Nom).ThenBy(user => user.Prenom)
                .Select(user => new ManagedUserViewModel
                {
                    Id = user.Id,
                    FullName = user.Prenom + " " + user.Nom,
                    Email = user.Email,
                    Role = user.Role,
                    Active = user.Actif
                }).ToListAsync(),
            LoginHistory = await context.HistoriquesConnexion.AsNoTracking().OrderByDescending(entry => entry.Date)
                .Take(100).Select(entry => new LoginHistoryViewModel
                {
                    Email = entry.Email,
                    Date = entry.Date,
                    Succeeded = entry.Reussie,
                    IpAddress = entry.AdresseIp
                }).ToListAsync()
        };
        var sections = new[] { "pharmacy", "users", "stock", "sales", "appearance", "security", "backup" };
        ViewData["Section"] = sections.Contains(section, StringComparer.Ordinal) ? section : "pharmacy";
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> UserDetails(int id)
    {
        var user = await context.Utilisateurs.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePharmacy([Bind(Prefix = "Pharmacy")] PharmacySettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["SettingsError"] = "Vérifiez les champs du formulaire et les formats de téléphone/email.";
            return RedirectToAction(nameof(Index), new { section = "pharmacy" });
        }
        var logoPath = model.LogoPath;
        if (model.LogoFile is { Length: > 0 } file)
        {
            if (file.Length > 2 * 1024 * 1024)
            {
                TempData["SettingsError"] = "Le logo ne doit pas dépasser 2 Mo.";
                return RedirectToAction(nameof(Index), new { section = "pharmacy" });
            }
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp"
            };
            if (!allowed.TryGetValue(extension, out var contentType) || file.ContentType != contentType)
            {
                TempData["SettingsError"] = "Choisissez une image PNG, JPG ou WebP valide.";
                return RedirectToAction(nameof(Index), new { section = "pharmacy" });
            }
            var uploads = Path.Combine(environment.WebRootPath, "uploads", "pharmacy");
            Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid().ToString("N") + extension;
            await using var stream = System.IO.File.Create(Path.Combine(uploads, fileName));
            await file.CopyToAsync(stream);
            logoPath = "/uploads/pharmacy/" + fileName;
        }
        await SaveValuesAsync(new Dictionary<string, string>
        {
            ["Pharmacy.Name"] = model.Name.Trim(), ["Pharmacy.Address"] = model.Address?.Trim() ?? "",
            ["Pharmacy.Phone"] = model.Phone?.Trim() ?? "", ["Pharmacy.Email"] = model.Email?.Trim() ?? "",
            ["Pharmacy.LogoPath"] = logoPath ?? ""
        });
        TempData["SettingsSuccess"] = "Les informations de la pharmacie ont été enregistrées.";
        return RedirectToAction(nameof(Index), new { section = "pharmacy" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveStock([Bind(Prefix = "Stock")] StockSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["SettingsError"] = "Les seuils doivent être des valeurs entières dans les plages indiquées.";
            return RedirectToAction(nameof(Index), new { section = "stock" });
        }
        await SaveValuesAsync(new Dictionary<string, string>
        {
            ["Stock.MinimumThreshold"] = model.MinimumThreshold.ToString(),
            ["Stock.EnableOutOfStockAlerts"] = model.EnableOutOfStockAlerts.ToString(),
            ["Stock.ExpiryAlertDays"] = model.ExpiryAlertDays.ToString()
        });
        TempData["SettingsSuccess"] = "Les paramètres de stock ont été enregistrés.";
        return RedirectToAction(nameof(Index), new { section = "stock" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSales([Bind(Prefix = "Sales")] SalesSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["SettingsError"] = "Vérifiez les modes de paiement et les paramètres de numérotation.";
            return RedirectToAction(nameof(Index), new { section = "sales" });
        }
        var modes = model.PaymentModes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!string.Equals(model.Currency, "MAD", StringComparison.OrdinalIgnoreCase) ||
            !System.Text.RegularExpressions.Regex.IsMatch(model.InvoicePrefix.Trim(), "^[A-Za-z0-9_-]+$") ||
            modes.Length == 0 || modes.Any(mode => mode.Length > 25))
        {
            TempData["SettingsError"] = "Devise MAD requise, préfixe limité aux lettres/chiffres/tirets et au moins un mode (25 caractères maximum chacun).";
            return RedirectToAction(nameof(Index), new { section = "sales" });
        }
        await SaveValuesAsync(new Dictionary<string, string>
        {
            ["Sales.Currency"] = model.Currency.Trim().ToUpperInvariant(),
            ["Sales.PaymentModes"] = string.Join(",", modes),
            ["Sales.InvoicePrefix"] = model.InvoicePrefix.Trim(),
            ["Sales.InvoiceNumberLength"] = model.InvoiceNumberLength.ToString()
        });
        TempData["SettingsSuccess"] = "Les paramètres de vente ont été enregistrés.";
        return RedirectToAction(nameof(Index), new { section = "sales" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAppearance([Bind(Prefix = "Appearance")] AppearanceSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["SettingsError"] = "Les couleurs doivent être au format hexadécimal #RRGGBB.";
            return RedirectToAction(nameof(Index), new { section = "appearance" });
        }
        await SaveValuesAsync(new Dictionary<string, string>
        {
            ["Appearance.PrimaryColor"] = model.PrimaryColor,
            ["Appearance.AccentColor"] = model.AccentColor,
            ["Appearance.CompactSidebar"] = model.CompactSidebar.ToString()
        });
        TempData["SettingsSuccess"] = "La personnalisation a été enregistrée.";
        return RedirectToAction(nameof(Index), new { section = "appearance" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSecurity([Bind(Prefix = "Security")] SecuritySettingsViewModel model)
    {
        if (model.SessionDurationHours is < 1 or > 24)
        {
            TempData["SettingsError"] = "La durée de session doit être comprise entre 1 et 24 heures.";
            return RedirectToAction(nameof(Index), new { section = "security" });
        }
        await SaveValuesAsync(new Dictionary<string, string>
        {
            ["Security.SessionDurationHours"] = model.SessionDurationHours.ToString()
        });
        TempData["SettingsSuccess"] = "La durée de session a été enregistrée. Elle sera appliquée aux prochaines connexions.";
        return RedirectToAction(nameof(Index), new { section = "security" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Security")] SecuritySettingsViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.NewPassword) || !ModelState.IsValid)
        {
            TempData["SettingsError"] = "Saisissez un nouveau mot de passe valide et confirmez-le à l'identique (8 caractères minimum).";
            return RedirectToAction(nameof(Index), new { section = "security" });
        }

        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await context.Utilisateurs.SingleAsync(item => item.Id == id);
        if (passwordHasher.VerifyHashedPassword(user, user.MotDePasseHash, model.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            TempData["SettingsError"] = "Le mot de passe actuel est incorrect.";
            return RedirectToAction(nameof(Index), new { section = "security" });
        }
        user.MotDePasseHash = passwordHasher.HashPassword(user, model.NewPassword);
        await context.SaveChangesAsync();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SettingsSuccess"] = "Mot de passe modifié. Reconnectez-vous avec votre nouveau mot de passe.";
        return RedirectToAction("Login", "Auth");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(CreateManagedUserViewModel model)
    {
        if (!AllowedRoles.Contains(model.Role, StringComparer.Ordinal))
            ModelState.AddModelError(nameof(model.Role), "Rôle non valide.");
        if (!ModelState.IsValid)
        {
            TempData["SettingsError"] = "Vérifiez les données du nouveau compte (mot de passe de 8 caractères minimum).";
            return RedirectToAction(nameof(Index), new { section = "users" });
        }
        var email = model.Email.Trim().ToUpperInvariant();
        if (await context.Utilisateurs.AnyAsync(user => user.Email.ToUpper() == email))
        {
            TempData["SettingsError"] = "Un utilisateur possède déjà cette adresse e-mail.";
            return RedirectToAction(nameof(Index), new { section = "users" });
        }
        var user = new Utilisateur { Nom = model.Nom.Trim(), Prenom = model.Prenom.Trim(), Email = email, Role = model.Role, Actif = true };
        user.MotDePasseHash = passwordHasher.HashPassword(user, model.Password);
        context.Utilisateurs.Add(user);
        await context.SaveChangesAsync();
        TempData["SettingsSuccess"] = "Le compte utilisateur a été créé.";
        return RedirectToAction(nameof(Index), new { section = "users" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUser(int id, string role, bool active)
    {
        if (!AllowedRoles.Contains(role, StringComparer.Ordinal)) return BadRequest();
        var user = await context.Utilisateurs.SingleOrDefaultAsync(item => item.Id == id);
        if (user is null) return NotFound();
        var currentId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsedId) ? parsedId : 0;
        if (user.Id == currentId && (!active || role != AppRoles.Admin))
        {
            TempData["SettingsError"] = "Vous ne pouvez pas désactiver votre propre compte ni retirer votre rôle Admin.";
            return RedirectToAction(nameof(Index), new { section = "users" });
        }
        if (user.Role == AppRoles.Admin && user.Actif && (!active || role != AppRoles.Admin) &&
            !await context.Utilisateurs.AnyAsync(item => item.Id != id && item.Actif && item.Role == AppRoles.Admin))
        {
            TempData["SettingsError"] = "Impossible de retirer le dernier compte Admin actif.";
            return RedirectToAction(nameof(Index), new { section = "users" });
        }
        user.Role = role;
        user.Actif = active;
        await context.SaveChangesAsync();
        TempData["SettingsSuccess"] = "Le compte utilisateur a été mis à jour.";
        return RedirectToAction(nameof(Index), new { section = "users" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Backup()
    {
        try
        {
            var backupPath = GetBackupPath("pharma-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".bak");
            Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
            await using var connection = new SqlConnection(context.Database.GetConnectionString());
            await connection.OpenAsync();
            var databaseSqlName = QuoteSqlIdentifier(connection.Database);
            await using var command = connection.CreateCommand();
            command.CommandText = $"BACKUP DATABASE {databaseSqlName} TO DISK = @path WITH COPY_ONLY, INIT";
            command.Parameters.Add(new SqlParameter("@path", SqlDbType.NVarChar, 4000) { Value = backupPath });
            await command.ExecuteNonQueryAsync();
            return PhysicalFile(backupPath, "application/octet-stream", Path.GetFileName(backupPath));
        }
        catch (Exception exception) when (exception is SqlException or IOException or UnauthorizedAccessException)
        {
            logger.LogError(exception, "SQL Server database backup failed.");
            TempData["SettingsError"] = "La sauvegarde a échoué. Vérifiez les permissions SQL Server sur le dossier de sauvegarde et consultez les journaux.";
            return RedirectToAction(nameof(Index), new { section = "backup" });
        }
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(1073741824)]
    public async Task<IActionResult> Restore(IFormFile backupFile, string confirmation)
    {
        if (confirmation != "RESTAURER" || backupFile is null || backupFile.Length == 0 ||
            !string.Equals(Path.GetExtension(backupFile.FileName), ".bak", StringComparison.OrdinalIgnoreCase))
        {
            TempData["SettingsError"] = "Sélectionnez un fichier .bak et saisissez RESTAURER pour confirmer.";
            return RedirectToAction(nameof(Index), new { section = "backup" });
        }

        var backupPath = GetBackupPath("restore-" + Guid.NewGuid().ToString("N") + ".bak");
        SqlConnection? restoreConnection = null;
        string? databaseSqlName = null;
        var databaseIsSingleUser = false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
            await using (var stream = System.IO.File.Create(backupPath))
                await backupFile.CopyToAsync(stream);

            var connectionString = context.Database.GetConnectionString();
            if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("Missing SQL Server connection string.");
            var builder = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" };
            databaseSqlName = QuoteSqlIdentifier(context.Database.GetDbConnection().Database);
            restoreConnection = new SqlConnection(builder.ConnectionString);
            await restoreConnection.OpenAsync();
            await using (var verify = restoreConnection.CreateCommand())
            {
                verify.CommandText = "RESTORE VERIFYONLY FROM DISK = @path";
                verify.Parameters.AddWithValue("@path", backupPath);
                await verify.ExecuteNonQueryAsync();
            }
            await using (var setSingleUser = restoreConnection.CreateCommand())
            {
                setSingleUser.CommandText = $"ALTER DATABASE {databaseSqlName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                await setSingleUser.ExecuteNonQueryAsync();
                databaseIsSingleUser = true;
            }
            await using (var restore = restoreConnection.CreateCommand())
            {
                restore.CommandText = $"RESTORE DATABASE {databaseSqlName} FROM DISK = @path WITH REPLACE";
                restore.Parameters.AddWithValue("@path", backupPath);
                await restore.ExecuteNonQueryAsync();
            }
            await using (var setMultiUser = restoreConnection.CreateCommand())
            {
                setMultiUser.CommandText = $"ALTER DATABASE {databaseSqlName} SET MULTI_USER";
                await setMultiUser.ExecuteNonQueryAsync();
                databaseIsSingleUser = false;
            }
            TempData["SettingsSuccess"] = "La base de données a été restaurée. L'application a été reconnectée à la base restaurée.";
        }
        catch (Exception exception) when (exception is SqlException or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            logger.LogError(exception, "SQL Server database restore failed.");
            if (databaseIsSingleUser && restoreConnection?.State == System.Data.ConnectionState.Open && databaseSqlName is not null)
            {
                try
                {
                    await using var recover = restoreConnection.CreateCommand();
                    recover.CommandText = $"ALTER DATABASE {databaseSqlName} SET MULTI_USER";
                    await recover.ExecuteNonQueryAsync();
                }
                catch (SqlException recoveryException)
                {
                    logger.LogCritical(recoveryException, "Could not return the database to MULTI_USER after a failed restore.");
                }
            }
            TempData["SettingsError"] = "La restauration a échoué. Vérifiez que le fichier est valide et accessible au service SQL Server; consultez les journaux pour les détails.";
        }
        finally
        {
            if (restoreConnection is not null) await restoreConnection.DisposeAsync();
            if (System.IO.File.Exists(backupPath))
            {
                try { System.IO.File.Delete(backupPath); }
                catch (IOException cleanupException) { logger.LogWarning(cleanupException, "Could not remove temporary database restore file."); }
            }
        }
        return RedirectToAction(nameof(Index), new { section = "backup" });
    }

    private async Task SaveValuesAsync(Dictionary<string, string> values)
    {
        var keys = values.Keys.ToArray();
        var existing = await context.ParametresSysteme.Where(setting => keys.Contains(setting.Cle)).ToListAsync();
        foreach (var pair in values)
        {
            var setting = existing.SingleOrDefault(item => item.Cle == pair.Key);
            if (setting is null) context.ParametresSysteme.Add(new ParametreSysteme { Cle = pair.Key, Valeur = pair.Value });
            else setting.Valeur = pair.Value;
        }
        await context.SaveChangesAsync();
    }

    private string GetBackupPath(string fileName)
    {
        var folder = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "App_Data", "DatabaseBackups"));
        return Path.Combine(folder, fileName);
    }

    private static string QuoteSqlIdentifier(string identifier) => "[" + identifier.Replace("]", "]]", StringComparison.Ordinal) + "]";
    private static string Get(IReadOnlyDictionary<string, string> values, string key, string fallback = "") => values.TryGetValue(key, out var value) ? value : fallback;
    private static int ReadInt(IReadOnlyDictionary<string, string> values, string key, int fallback) => int.TryParse(Get(values, key), out var value) ? value : fallback;
    private static bool ReadBool(IReadOnlyDictionary<string, string> values, string key, bool fallback) => bool.TryParse(Get(values, key), out var value) ? value : fallback;
}
