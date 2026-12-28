using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class CategoriesController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    [Authorize(Policy = AppPolicies.SearchCategories)]
    public async Task<IActionResult> Index()
    {
        var model = await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Libelle)
            .Select(category => new CategorieListItemViewModel
            {
                Id = category.Id,
                Libelle = category.Libelle,
                Description = category.Description,
                NombreMedicaments = category.Medicaments.Count
            })
            .ToListAsync();

        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.SearchCategories)]
    public async Task<IActionResult> Details(int id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new CategorieDetailsViewModel
            {
                Id = item.Id,
                Libelle = item.Libelle,
                Description = item.Description,
                Medicaments = item.Medicaments
                    .OrderBy(medicament => medicament.Nom)
                    .Select(medicament => new MedicamentListItemViewModel
                    {
                        Id = medicament.Id,
                        Nom = medicament.Nom,
                        CodeBarres = medicament.Reference,
                        Categorie = item.Libelle,
                        Fournisseur = medicament.Fournisseur == null ? null : medicament.Fournisseur.Nom,
                        PrixVente = medicament.PrixVente,
                        QuantiteDisponible = medicament.Lots.Sum(lot => lot.QuantiteDisponible),
                        SeuilAlerte = medicament.SeuilAlerte,
                        DatePeremptionProche = medicament.Lots
                            .Where(lot => lot.QuantiteDisponible > 0)
                            .Select(lot => (DateTime?)lot.DatePeremption)
                            .Min(),
                        Actif = medicament.Actif
                    })
                    .ToList()
            })
            .SingleOrDefaultAsync();

        return category is null ? NotFound() : View(category);
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public IActionResult Create() => View(new CategorieFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public async Task<IActionResult> Create(CategorieFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var libelle = model.Libelle.Trim();
        if (await context.Categories.AnyAsync(category => category.Libelle == libelle))
        {
            ModelState.AddModelError(nameof(model.Libelle), "Une catégorie porte déjà ce libellé.");
            return View(model);
        }

        context.Categories.Add(new Categorie
        {
            Libelle = libelle,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
        });

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(model.Libelle), "Une catégorie porte déjà ce libellé.");
            return View(model);
        }

        TempData["SuccessMessage"] = "La catégorie a été ajoutée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await context.Categories.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        if (category is null)
        {
            return NotFound();
        }

        return View(new CategorieFormViewModel
        {
            Id = category.Id,
            Libelle = category.Libelle,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public async Task<IActionResult> Edit(int id, CategorieFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = await context.Categories.SingleOrDefaultAsync(item => item.Id == id);
        if (category is null)
        {
            return NotFound();
        }

        var libelle = model.Libelle.Trim();
        if (await context.Categories.AnyAsync(item => item.Id != id && item.Libelle == libelle))
        {
            ModelState.AddModelError(nameof(model.Libelle), "Une catégorie porte déjà ce libellé.");
            return View(model);
        }

        category.Libelle = libelle;
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(model.Libelle), "Une catégorie porte déjà ce libellé.");
            return View(model);
        }

        TempData["SuccessMessage"] = "La catégorie a été modifiée.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .Select(item => new CategorieListItemViewModel
            {
                Id = item.Id,
                Libelle = item.Libelle,
                Description = item.Description,
                NombreMedicaments = item.Medicaments.Count
            })
            .SingleOrDefaultAsync(item => item.Id == id);

        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageCategories)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await context.Categories.SingleOrDefaultAsync(item => item.Id == id);
        if (category is null)
        {
            return NotFound();
        }

        if (await context.Medicaments.AnyAsync(medicament => medicament.CategorieId == id))
        {
            TempData["ErrorMessage"] = "Cette catégorie contient des médicaments et ne peut pas être supprimée.";
            return RedirectToAction(nameof(Details), new { id });
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "La catégorie a été supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException sqlException &&
        sqlException.Number is 2601 or 2627;
}
