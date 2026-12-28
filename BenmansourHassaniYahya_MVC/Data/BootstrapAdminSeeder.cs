using System.ComponentModel.DataAnnotations;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Data;

public static class BootstrapAdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Configurez BootstrapAdmin:Email et BootstrapAdmin:Password ensemble pour créer le premier administrateur.");
        }

        email = email.Trim().ToUpperInvariant();
        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException("BootstrapAdmin:Email doit être une adresse e-mail valide.");
        }

        if (password.Length < 12)
        {
            throw new InvalidOperationException("BootstrapAdmin:Password doit contenir au moins 12 caractères.");
        }

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var existingUser = await context.Utilisateurs
            .SingleOrDefaultAsync(user => user.Email.ToUpper() == email);

        if (existingUser is not null)
        {
            if (!string.Equals(existingUser.Role, AppRoles.Admin, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "L'adresse BootstrapAdmin:Email existe déjà et n'appartient pas à un administrateur.");
            }

            return;
        }

        var admin = new Utilisateur
        {
            Nom = "Administrateur",
            Prenom = "Compte initial",
            Email = email,
            Role = AppRoles.Admin,
            Actif = true
        };
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Utilisateur>>();
        admin.MotDePasseHash = passwordHasher.HashPassword(admin, password);

        context.Utilisateurs.Add(admin);
        await context.SaveChangesAsync();
    }
}
