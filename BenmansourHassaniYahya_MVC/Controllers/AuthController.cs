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

[Authorize(Roles = AppRoles.Admin)]
public class AuthController(
    ApplicationDbContext context,
    IPasswordHasher<Utilisateur> passwordHasher) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToUpperInvariant();
        var user = await context.Utilisateurs
            .SingleOrDefaultAsync(candidate => candidate.Email.ToUpper() == email);
        var verification = user is { Actif: true }
            ? passwordHasher.VerifyHashedPassword(user, user.MotDePasseHash, model.Password)
            : PasswordVerificationResult.Failed;

        if (verification == PasswordVerificationResult.Failed)
        {
            context.HistoriquesConnexion.Add(new HistoriqueConnexion
            {
                Email = email,
                Date = DateTime.UtcNow,
                Reussie = false,
                AdresseIp = HttpContext.Connection.RemoteIpAddress?.ToString()
            });
            await context.SaveChangesAsync();
            ModelState.AddModelError(string.Empty, "Adresse e-mail ou mot de passe incorrect.");
            return View(model);
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user!.MotDePasseHash = passwordHasher.HashPassword(user, model.Password);
            await context.SaveChangesAsync();
        }

        context.HistoriquesConnexion.Add(new HistoriqueConnexion
        {
            Email = user!.Email,
            Date = DateTime.UtcNow,
            Reussie = true,
            AdresseIp = HttpContext.Connection.RemoteIpAddress?.ToString()
        });
        await context.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.Prenom} {user.Nom}"),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var properties = new AuthenticationProperties { IsPersistent = model.RememberMe };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel { Role = AppRoles.Pharmacien });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role is not AppRoles.Admin and not AppRoles.Pharmacien and not AppRoles.Employe)
        {
            ModelState.AddModelError(nameof(model.Role), "Le rôle sélectionné n'est pas valide.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToUpperInvariant();
        if (await context.Utilisateurs.AnyAsync(user => user.Email.ToUpper() == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte utilise déjà cette adresse e-mail.");
            return View(model);
        }

        var user = new Utilisateur
        {
            Nom = model.Nom.Trim(),
            Prenom = model.Prenom.Trim(),
            Email = email,
            Role = model.Role,
            Actif = true
        };
        user.MotDePasseHash = passwordHasher.HashPassword(user, model.Password);

        context.Utilisateurs.Add(user);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.GetBaseException() is SqlException sqlException &&
            (sqlException.Number is 2601 or 2627))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte utilise déjà cette adresse e-mail.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Le compte a été créé. L'utilisateur peut maintenant se connecter.";
        return RedirectToAction(nameof(Register));
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();
}
