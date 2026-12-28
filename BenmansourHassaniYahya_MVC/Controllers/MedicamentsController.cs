using System.Security.Claims;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class MedicamentsController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    [Authorize(Policy = AppPolicies.SearchMedicaments)]
    public async Task<IActionResult> Index(string? recherche)
    {
        var medicaments = context.Medicaments
            .AsNoTracking()
            .Include(medicament => medicament.Categorie)
            .Include(medicament => medicament.Fournisseur)
            .Include(medicament => medicament.Lots)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var terme = recherche.Trim();
            medicaments = medicaments.Where(medicament =>
                medicament.Nom.Contains(terme) || medicament.Reference.Contains(terme));
        }

        var model = await medicaments
            .OrderBy(medicament => medicament.Nom)
            .Select(medicament => new MedicamentListItemViewModel
            {
                Id = medicament.Id,
                Nom = medicament.Nom,
                CodeBarres = medicament.Reference,
                Categorie = medicament.Categorie.Libelle,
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
            .ToListAsync();

        ViewData["Recherche"] = recherche;
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.SearchMedicaments)]
    public async Task<IActionResult> Details(int id)
    {
        var medicament = await context.Medicaments
            .AsNoTracking()
            .Include(item => item.Categorie)
            .Include(item => item.Fournisseur)
            .Include(item => item.Lots)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        var model = new MedicamentDetailsViewModel
        {
            Id = medicament.Id,
            Nom = medicament.Nom,
            CodeBarres = medicament.Reference,
            CategorieId = medicament.CategorieId,
            Description = medicament.Description,
            Categorie = medicament.Categorie.Libelle,
            Fournisseur = medicament.Fournisseur?.Nom,
            PrixAchat = medicament.PrixAchat,
            PrixVente = medicament.PrixVente,
            SeuilAlerte = medicament.SeuilAlerte,
            QuantiteDisponible = medicament.Lots.Sum(lot => lot.QuantiteDisponible),
            DatePeremptionProche = medicament.Lots
                .Where(lot => lot.QuantiteDisponible > 0)
                .Select(lot => (DateTime?)lot.DatePeremption)
                .Min(),
            Actif = medicament.Actif,
            Lots = medicament.Lots
                .Where(lot => lot.QuantiteDisponible > 0)
                .OrderBy(lot => lot.DatePeremption)
                .Select(lot => new LotDetailsViewModel
                {
                    NumeroLot = lot.NumeroLot,
                    DatePeremption = lot.DatePeremption,
                    QuantiteDisponible = lot.QuantiteDisponible
                })
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Create()
    {
        var model = new MedicamentFormViewModel();
        await LoadSelectionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Create(MedicamentFormViewModel model)
    {
        await ValidatePricesAndStockAsync(model);
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(model);
            return View(model);
        }

        var codeBarres = model.CodeBarres.Trim();
        if (await context.Medicaments.AnyAsync(item => item.Reference == codeBarres))
        {
            ModelState.AddModelError(nameof(model.CodeBarres), "Ce code-barres est déjà utilisé.");
            await LoadSelectionsAsync(model);
            return View(model);
        }

        var medicament = new Medicament
        {
            Nom = model.Nom.Trim(),
            Reference = codeBarres,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            CategorieId = model.CategorieId!.Value,
            FournisseurId = model.FournisseurId,
            PrixAchat = model.PrixAchat,
            PrixVente = model.PrixVente,
            SeuilAlerte = model.SeuilAlerte
        };
        context.Medicaments.Add(medicament);

        if (model.QuantiteInitiale > 0)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var utilisateurId))
            {
                ModelState.AddModelError(string.Empty, "Votre session utilisateur est invalide. Reconnectez-vous avant de créer un médicament.");
                await LoadSelectionsAsync(model);
                return View(model);
            }

            var lotInitial = CreateInitialLot(medicament, model.QuantiteInitiale, model.DatePeremption!.Value);
            context.Lots.Add(lotInitial);
            context.MouvementsStock.Add(new MouvementStock
            {
                Lot = lotInitial,
                Type = "ENTREE",
                Quantite = model.QuantiteInitiale,
                Date = DateTime.UtcNow,
                Motif = "Stock initial à la création du médicament",
                UtilisateurId = utilisateurId
            });
        }

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(model.CodeBarres), "Ce code-barres est déjà utilisé.");
            await LoadSelectionsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Le médicament a été ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Edit(int id)
    {
        var medicament = await context.Medicaments
            .AsNoTracking()
            .Include(item => item.Lots)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        var model = new MedicamentFormViewModel
        {
            Id = medicament.Id,
            Nom = medicament.Nom,
            CodeBarres = medicament.Reference,
            Description = medicament.Description,
            CategorieId = medicament.CategorieId,
            FournisseurId = medicament.FournisseurId,
            PrixAchat = medicament.PrixAchat,
            PrixVente = medicament.PrixVente,
            SeuilAlerte = medicament.SeuilAlerte,
            QuantiteInitiale = medicament.Lots.Sum(lot => lot.QuantiteDisponible),
            DatePeremption = medicament.Lots
                .Where(lot => lot.QuantiteDisponible > 0)
                .Select(lot => (DateTime?)lot.DatePeremption)
                .Min()
        };
        await LoadSelectionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Edit(int id, MedicamentFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var medicament = await context.Medicaments.SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        await ValidatePricesAndStockAsync(model, validateInitialStock: false);
        if (!ModelState.IsValid)
        {
            await LoadCurrentInventoryAsync(model, id);
            await LoadSelectionsAsync(model);
            return View(model);
        }

        var codeBarres = model.CodeBarres.Trim();
        if (await context.Medicaments.AnyAsync(item => item.Id != id && item.Reference == codeBarres))
        {
            ModelState.AddModelError(nameof(model.CodeBarres), "Ce code-barres est déjà utilisé.");
            await LoadCurrentInventoryAsync(model, id);
            await LoadSelectionsAsync(model);
            return View(model);
        }

        medicament.Nom = model.Nom.Trim();
        medicament.Reference = codeBarres;
        medicament.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        medicament.CategorieId = model.CategorieId!.Value;
        medicament.FournisseurId = model.FournisseurId;
        medicament.PrixAchat = model.PrixAchat;
        medicament.PrixVente = model.PrixVente;
        medicament.SeuilAlerte = model.SeuilAlerte;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(model.CodeBarres), "Ce code-barres est déjà utilisé.");
            await LoadCurrentInventoryAsync(model, id);
            await LoadSelectionsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Le médicament a été modifié.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Delete(int id)
    {
        var medicament = await context.Medicaments
            .AsNoTracking()
            .Include(item => item.Categorie)
            .Include(item => item.Lots)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        return View(new MedicamentListItemViewModel
        {
            Id = medicament.Id,
            Nom = medicament.Nom,
            CodeBarres = medicament.Reference,
            Categorie = medicament.Categorie.Libelle,
            QuantiteDisponible = medicament.Lots.Sum(lot => lot.QuantiteDisponible),
            Actif = medicament.Actif
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medicament = await context.Medicaments
            .Include(item => item.Lots)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        if (medicament.Lots.Count > 0)
        {
            medicament.Actif = false;
            TempData["SuccessMessage"] = "Le médicament a été archivé afin de préserver l'historique des lots et des ventes.";
        }
        else
        {
            context.Medicaments.Remove(medicament);
            TempData["SuccessMessage"] = "Le médicament a été supprimé.";
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageMedicaments)]
    public async Task<IActionResult> Restore(int id)
    {
        var medicament = await context.Medicaments.SingleOrDefaultAsync(item => item.Id == id);
        if (medicament is null)
        {
            return NotFound();
        }

        medicament.Actif = true;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Le médicament a été réactivé.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectionsAsync(MedicamentFormViewModel model)
    {
        model.Categories = await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Libelle)
            .Select(category => new SelectListItem(category.Libelle, category.Id.ToString()))
            .ToListAsync();
        model.Fournisseurs = await context.Fournisseurs
            .AsNoTracking()
            .OrderBy(fournisseur => fournisseur.Nom)
            .Select(fournisseur => new SelectListItem(fournisseur.Nom, fournisseur.Id.ToString()))
            .ToListAsync();
    }

    private async Task LoadCurrentInventoryAsync(MedicamentFormViewModel model, int id)
    {
        var lots = await context.Lots
            .AsNoTracking()
            .Where(lot => lot.MedicamentId == id && lot.QuantiteDisponible > 0)
            .Select(lot => new { lot.QuantiteDisponible, lot.DatePeremption })
            .ToListAsync();
        model.QuantiteInitiale = lots.Sum(lot => lot.QuantiteDisponible);
        model.DatePeremption = lots.Count == 0 ? null : lots.Min(lot => lot.DatePeremption);
    }

    private static Lot CreateInitialLot(Medicament medicament, int quantity, DateTime expirationDate) => new()
    {
        Medicament = medicament,
        NumeroLot = $"INIT-{Guid.NewGuid():N}",
        DateReception = DateTime.Today,
        DatePeremption = expirationDate.Date,
        QuantiteInitiale = quantity,
        QuantiteDisponible = quantity,
        PrixAchatUnitaire = medicament.PrixAchat
    };

    private async Task ValidatePricesAndStockAsync(MedicamentFormViewModel model, bool validateInitialStock = true)
    {
        if (model.CategorieId.HasValue && !await context.Categories.AnyAsync(category => category.Id == model.CategorieId.Value))
        {
            ModelState.AddModelError(nameof(model.CategorieId), "La catégorie sélectionnée n'existe pas.");
        }

        if (model.FournisseurId.HasValue && !await context.Fournisseurs.AnyAsync(fournisseur => fournisseur.Id == model.FournisseurId.Value))
        {
            ModelState.AddModelError(nameof(model.FournisseurId), "Le fournisseur sélectionné n'existe pas.");
        }

        if (model.PrixVente < model.PrixAchat)
        {
            ModelState.AddModelError(nameof(model.PrixVente), "Le prix de vente ne peut pas être inférieur au prix d'achat.");
        }

        if (validateInitialStock && model.QuantiteInitiale > 0)
        {
            if (!model.DatePeremption.HasValue)
            {
                ModelState.AddModelError(nameof(model.DatePeremption), "La date d'expiration est requise pour un stock initial positif.");
            }
            else if (model.DatePeremption.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.DatePeremption), "La date d'expiration ne peut pas être passée.");
            }
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException sqlException &&
        sqlException.Number is 2601 or 2627;
}
