using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class SearchController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Suggest(string? term)
    {
        var groups = new List<object>();
        if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            return Json(new { groups });

        var value = term.Trim();
        if (value.Length > 100) return BadRequest("La recherche ne peut pas dépasser 100 caractères.");

        var medicines = await context.Medicaments.AsNoTracking()
            .Where(item => item.Actif && (item.Nom.Contains(value) || item.Reference.Contains(value)))
            .OrderBy(item => item.Nom).Take(5)
            .Select(item => new { item.Id, item.Nom, item.Reference })
            .ToListAsync();
        AddGroup(groups, "Médicaments", medicines.Select(item => new SearchSuggestionViewModel
        {
            Category = "Médicaments", Label = item.Nom, Detail = item.Reference,
            Url = Url.Action("Details", "Medicaments", new { id = item.Id }) ?? string.Empty
        }));

        if (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Pharmacien))
        {
            var categories = await context.Categories.AsNoTracking()
                .Where(item => item.Libelle.Contains(value))
                .OrderBy(item => item.Libelle).Take(5)
                .Select(item => new { item.Id, item.Libelle })
                .ToListAsync();
            AddGroup(groups, "Catégories", categories.Select(item => new SearchSuggestionViewModel
            {
                Category = "Catégories", Label = item.Libelle, Detail = "Catégorie du catalogue",
                Url = Url.Action("Details", "Categories", new { id = item.Id }) ?? string.Empty
            }));

            var suppliers = await context.Fournisseurs.AsNoTracking()
                .Where(item => item.Nom.Contains(value) || (item.Email != null && item.Email.Contains(value)))
                .OrderBy(item => item.Nom).Take(5)
                .Select(item => new { item.Id, item.Nom, item.Telephone })
                .ToListAsync();
            AddGroup(groups, "Fournisseurs", suppliers.Select(item => new SearchSuggestionViewModel
            {
                Category = "Fournisseurs", Label = item.Nom, Detail = item.Telephone ?? "Fournisseur",
                Url = Url.Action("Details", "Fournisseurs", new { id = item.Id }) ?? string.Empty
            }));
        }

        if (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Pharmacien) || User.IsInRole(AppRoles.Employe))
        {
            var sales = await context.Ventes.AsNoTracking()
                .Where(item => item.NumeroVente.Contains(value))
                .OrderByDescending(item => item.DateVente).Take(5)
                .Select(item => new { item.Id, item.NumeroVente, item.DateVente, item.Total })
                .ToListAsync();
            AddGroup(groups, "Ventes", sales.Select(item => new SearchSuggestionViewModel
            {
                Category = "Ventes", Label = item.NumeroVente,
                Detail = item.DateVente.ToLocalTime().ToString("dd/MM/yyyy") + " · " + item.Total.ToString("N2") + " MAD",
                Url = Url.Action("Details", "Ventes", new { id = item.Id }) ?? string.Empty
            }));
        }

        if (User.IsInRole(AppRoles.Admin))
        {
            var users = await context.Utilisateurs.AsNoTracking()
                .Where(item => item.Nom.Contains(value) || item.Prenom.Contains(value) || item.Email.Contains(value))
                .OrderBy(item => item.Nom).ThenBy(item => item.Prenom).Take(5)
                .Select(item => new { item.Id, item.Nom, item.Prenom, item.Email, item.Role })
                .ToListAsync();
            AddGroup(groups, "Utilisateurs", users.Select(item => new SearchSuggestionViewModel
            {
                Category = "Utilisateurs", Label = item.Prenom + " " + item.Nom,
                Detail = item.Email + " · " + item.Role,
                Url = Url.Action("UserDetails", "Settings", new { id = item.Id }) ?? string.Empty
            }));
        }

        return Json(new { groups });
    }

    private static void AddGroup(List<object> groups, string category, IEnumerable<SearchSuggestionViewModel> items)
    {
        var results = items.ToList();
        if (results.Count > 0) groups.Add(new { category, results });
    }
}
