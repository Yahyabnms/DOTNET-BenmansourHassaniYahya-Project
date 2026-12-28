using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class FournisseursController(ApplicationDbContext context) : Controller
{
    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Index()
    {
        var model = await context.Fournisseurs.AsNoTracking()
            .OrderBy(f => f.Nom)
            .Select(f => new FournisseurListViewModel
            {
                Id = f.Id,
                Nom = f.Nom,
                Telephone = f.Telephone,
                Email = f.Email,
                Adresse = f.Adresse,
                NombreMedicaments = f.Medicaments.Count
            }).ToListAsync();
        return View(model);
    }

    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Details(int id)
    {
        var f = await context.Fournisseurs.AsNoTracking()
            .Include(x => x.Medicaments).ThenInclude(m => m.Lots)
            .Include(x => x.Approvisionnements)
            .SingleOrDefaultAsync(x => x.Id == id);
        return f is null ? NotFound() : View(f);
    }

    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public IActionResult Create() => View(new FournisseurFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Create(FournisseurFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        context.Fournisseurs.Add(new Fournisseur
        {
            Nom = model.Nom.Trim(), Telephone = model.Telephone?.Trim(), Email = model.Email?.Trim(),
            Adresse = model.Adresse?.Trim(), Contact = model.InformationsComplementaires?.Trim()
        });
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Le fournisseur a été ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Edit(int id)
    {
        var f = await context.Fournisseurs.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (f is null) return NotFound();
        return View(new FournisseurFormViewModel { Id = f.Id, Nom = f.Nom, Telephone = f.Telephone, Email = f.Email, Adresse = f.Adresse, InformationsComplementaires = f.Contact });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Edit(int id, FournisseurFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        var f = await context.Fournisseurs.SingleOrDefaultAsync(x => x.Id == id);
        if (f is null) return NotFound();
        f.Nom = model.Nom.Trim(); f.Telephone = model.Telephone?.Trim(); f.Email = model.Email?.Trim();
        f.Adresse = model.Adresse?.Trim(); f.Contact = model.InformationsComplementaires?.Trim();
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Le fournisseur a été modifié.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> Delete(int id)
    {
        var f = await context.Fournisseurs.AsNoTracking().Include(x => x.Medicaments).SingleOrDefaultAsync(x => x.Id == id);
        return f is null ? NotFound() : View(f);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageSuppliers)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var f = await context.Fournisseurs.Include(x => x.Medicaments).Include(x => x.Approvisionnements).SingleOrDefaultAsync(x => x.Id == id);
        if (f is null) return NotFound();
        if (f.Medicaments.Count > 0 || f.Approvisionnements.Count > 0)
        {
            TempData["ErrorMessage"] = "Ce fournisseur ne peut pas être supprimé car il est associé à des données.";
            return RedirectToAction(nameof(Delete), new { id });
        }
        context.Fournisseurs.Remove(f); await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Le fournisseur a été supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
